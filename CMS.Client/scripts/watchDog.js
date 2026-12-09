// @ts-check
const {
  app,
  BrowserWindow,
  powerSaveBlocker,
  webContents,
} = require('electron')
const {
  getCpuMemory,
  memoryPad,
  forceGC,
  cpuPad,
  getProcessUsageList,
  numberPad,
  getRequestCount,
} = require('./utils')
const config = require('./config')
const { logError } = require('./log/report/utils')

// render-process-gone reload
app.on('render-process-gone', (event, webContents, details) => {
  console.log(
    '[watchDog]',
    '[render-process-gone-memory]',
    memoryPad(getCpuMemory().memory)
  )
  webContents.reload()
  webContents.once('did-finish-load', () => {
    console.warn(
      '[watchDog]',
      '[render-process-gone]',
      '[reload]',
      !webContents.isDestroyed() && webContents.id,
      webContents.getURL()
    )
  })
})

// 卡死检测
app.on('web-contents-created', (event, contents) => {
  let killTimer

  contents.on('unresponsive', () => {
    killTimer = setTimeout(() => {
      console.warn(
        '[watchDog]',
        '[unresponsive]',
        '[kill]',
        !contents.isDestroyed() && contents.id,
        contents.getURL()
      )
      killProcessByBrowserWindow(BrowserWindow.fromWebContents(contents))
    }, config.watchDogUnresponsiveRestartDelay)
  })

  contents.on('responsive', () => {
    clearTimeout(killTimer)
  })
})

let closeDevToolsReach = false

// 定时检测
setInterval(async () => {
  let { memory } = getCpuMemory()
  const wins = BrowserWindow.getAllWindows()
  const urls = wins.map((w) => w.webContents.getURL())

  // 渲染进程残留检测
  // TODO 还有一种情况是主进程都没有，渲染进程还在
  webContents.getAllWebContents().forEach((wc, i) => {
    const win = BrowserWindow.fromWebContents(wc)

    // BrowserWindow 不存在了，但是 webContents 还在
    // 此时在任务管理器可看到有多余的渲染进程残留，原因不明
    // 有一种情况是 h5 window.open 多次快速打开同名窗口且快速关闭
    if (!win) {
      console.error(
        '[watchDog]',
        '渲染进程残留',
        !wc.isDestroyed() && wc.id,
        wc.getURL()
      )
      logError(`electron Error: 渲染进程残留`, { url: wc.getURL() })

      try {
        // 手动销毁
        // @ts-ignore 文档上没有，实际有
        wc.destroy()
      } catch (_) {}
    }
  })

  // 主进程残留检测（一个窗口都没了）
  if (!wins.length) {
    logError(`electron Error: 主进程残留`)
    setTimeout(() => {
      process.exit(1)
    }, 3000)
  }

  // ? > closeDevTools
  if (memory > config.watchDogCloseDevToolsMemory) {
    if (!closeDevToolsReach) {
      closeDevToolsReach = true
      console.log(
        '[watchDog]',
        '内存达到关闭开发者工具阈值',
        memoryPad(memory),
        '>',
        memoryPad(config.watchDogCloseDevToolsMemory)
      )

      // ? > x devTools
      wins.forEach((w) => {
        if (w.webContents.isDevToolsOpened()) {
          console.log('[watchDog]', '开发者工具是打开的，关闭它')

          w.webContents.closeDevTools()
        }
      })

      forceGC()
      memory = getCpuMemory().memory
      console.log('[watchDog]', '[forceGC]', memoryPad(memory))
    }
  } else {
    closeDevToolsReach = false
  }

  // ? > reload
  if (config.watchDogReloadMemory && memory > config.watchDogReloadMemory) {
    console.error(
      '[watchDog]',
      '内存过大',
      memoryPad(memory),
      '>',
      memoryPad(config.watchDogReloadMemory),
      urls
    )
    logError(`electron Error: watchDog reload`, { urls })

    // kill
    wins.map(killProcessByBrowserWindow)
  }
}, config.watchDogInterval)

// 定时日志
setInterval(async () => {
  const processUsageList = await getProcessUsageList()
  const { cpu, memory } = getCpuMemory()
  const cms2Memory = processUsageList
    .filter((e) => e.name.match(/cms2/i))
    .reduce((sum, e) => {
      return sum + e.memory
    }, 0)

  console.log(
    '[watchDog]',
    '[cpu memory requestCount]',
    cpuPad(cpu),
    memoryPad(memory),
    getRequestCount()
  )

  console.info(
    '[watchDog]',
    `[processes]`,
    `(${processUsageList.length})`,
    `sum(cms2): ${numberPad(cms2Memory, 8)} MB`,
    processUsageList
      .filter((e, i) => i < 5 || e.name.match(/cms/i))
      .reduce((acc, cur) => {
        acc += [
          String(cur.pid).padStart(10),
          String(cur.name).padEnd(30),
          memoryPad(cur.memory),
          cur.command,
          '\n',
        ].join('  ')
        return acc
      }, '\n')
  )
}, config.watchDogLogInterval)

// !sleep
powerSaveBlocker.start('prevent-app-suspension')
powerSaveBlocker.start('prevent-display-sleep')

function killProcessByBrowserWindow(browserWindow) {
  const c = browserWindow.webContents
  const pid = c.getOSProcessId()
  try {
    console.log('[watchDog]', '杀死渲染进程', pid, c.getURL())
    process.kill(pid)
    console.log('[watchDog]', '杀死渲染进程成功', pid)
  } catch (error) {
    console.warn('[watchDog]', '杀死渲染进程失败', pid, error)
  }
}
