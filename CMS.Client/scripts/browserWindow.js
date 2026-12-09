const { app, dialog, BrowserWindow, screen } = require('electron')
const config = require('./config.js')
const {
  PATH,
  parseCommandLineArgs,
  parseCustomScreen,
  fadeInWindow,
} = require('./utils.js')

// 服务器地址
let baseURL = config.baseURL
// h5 入口
const index = `${config.index || baseURL}?baseURL=${baseURL}`
// 图标
const EDITING_ICO = PATH(`/images/editing${app.isPackaged ? '' : '.dev'}.ico`)
const RUNNING_ICO = PATH('/images/running.ico')
/**
 * 通用窗口参数
 * @type {WindowOptions} */
const commonWindowOptions = {
  width: 1600,
  height: 900,
  frame: config.screenIdentify,
  backgroundColor: '#252529',
  maximizable: !config.screenIdentify,
  autoHideMenuBar: true,
  // transparent: true,
  icon: RUNNING_ICO,
  webPreferences: {
    preload: PATH('scripts/preload.js'),
    nodeIntegrationInSubFrames: true,
    webSecurity: false,
    nodeIntegration: true,
    contextIsolation: false,
  },
}
/**@type Record<string, any> */
let commandLineArgs = {
  mode: 'editing',
}

/**
 * 与通用窗口参数合并多个窗口参数
 * @param {...WindowOptions} optionsList
 * @returns {WindowOptions} */
function mergeCommonWindowOptions(...optionsList) {
  let newOptions = {
    ...commonWindowOptions,
    webPreferences: {
      ...commonWindowOptions.webPreferences,
    },
  }

  for (const options of optionsList) {
    newOptions = {
      ...newOptions,
      ...options,
      webPreferences: {
        ...newOptions.webPreferences,
        ...options.webPreferences,
      },
    }
  }

  return newOptions
}

/**
 * 新建窗口
 * @param {WindowOptions} options
 * @returns
 */
function newWindow(options = {}) {
  const winOptions = mergeCommonWindowOptions(options)
  const win = new BrowserWindow({
    ...winOptions,
    show: false,
  })

  return win
}

function getWindowArea() {
  let displays = screen.getAllDisplays()
  function BubbleSort(arr) {
    return arr.sort(function (a, b) {
      const comparison1 = a.bounds.y - b.bounds.y
      const comparison2 = a.bounds.x - b.bounds.x

      if (comparison1 === 0) {
        return comparison2
      } else {
        return comparison1
      }
    })
  }
  let primaryDisplay = BubbleSort(displays)
  let minX,
    minY,
    maxWidthDisplay,
    maxHeightDisplay,
    bounds = {}
  minX = primaryDisplay.reduce((prev, curr) => {
    return Math.min(prev, curr.bounds.x)
  }, Infinity)
  minY = primaryDisplay.reduce((prev, curr) => {
    return Math.min(prev, curr.bounds.y)
  }, Infinity)
  // 最大 x + width, 最大 y + height
  maxWidthDisplay = primaryDisplay.reduce((prev, curr) => {
    return prev &&
      prev.bounds.x + prev.bounds.width >= curr.bounds.x + curr.bounds.width
      ? prev
      : curr
  }, primaryDisplay[0])
  maxHeightDisplay = primaryDisplay.reduce((prev, curr) => {
    return prev &&
      prev.bounds.y + prev.bounds.height >= curr.bounds.y + curr.bounds.height
      ? prev
      : curr
  }, primaryDisplay[0])

  bounds.x = minX
  bounds.y = minY
  bounds.width =
    maxWidthDisplay.bounds.x + maxWidthDisplay.bounds.width - bounds.x
  bounds.height =
    maxHeightDisplay.bounds.y + maxHeightDisplay.bounds.height - bounds.y

  return { bounds, primaryDisplay }
}

/**
 * 创建主窗口
 * @param {*} options 命令行参数
 * @param {WindowOptions} winOptions
 */
async function createMainWindow(options, winOptions = {}) {
  /**@type BrowserWindow  */
  let win
  let { url } = options

  win = newWindow(winOptions)
  win.setOpacity(0)
  win.maximize()
  win.setProgressBar(0.2, { mode: 'paused' })
  let windowArea = getWindowArea()

  win.webContents.once('did-navigate', () => {
    win.setProgressBar(0.5, { mode: 'paused' })
  })
  win.once('ready-to-show', () => {
    win.setProgressBar(0.8, { mode: 'paused' })

    setTimeout(async () => {
      win.setProgressBar(1, { mode: 'paused' })
      await fadeInWindow(win)
      win.setProgressBar(-1)

      closeLaunchWindow()
    }, 1000)

    if (config.screenIdentify) {
      win.setBounds(windowArea.bounds)
    }
  })
  win.once('closed', () => {
    closeLaunchWindow()
  })

  load()
  function load() {
    loadErrorReTry()
    function loadErrorReTry(count = 0) {
      win
        .loadURL(url)
        .then(() => {
          if (count > 0) {
            console.warn('[loadErrorReTry]', 'success', count)
          }
        })
        .catch((error) => {
          if (count > config.indexLoadErrorRetryCount) {
            console.error('[loadErrorReTry]', 'stop', count)
            dialog.showMessageBox({
              type: 'error',
              message: String(error),
            })
            win.loadURL(PATH('/htmls/404.html'))
            return
          }

          setTimeout(() => {
            console.warn('[loadErrorReTry]', 'error', count)
            loadErrorReTry(count + 1)
          }, config.indexLoadErrorRetryDelay)
        })
    }
  }
}

// 启动窗口
let launchWindow
const launchURL = PATH(config.launchIndex)
const showLaunchWindow = () => {
  launchWindow = new BrowserWindow({
    frame: false,
    resizable: false,
    transparent: true,
  })

  launchWindow.setSkipTaskbar(true)
  launchWindow.setOpacity(0)
  launchWindow.maximize()
  launchWindow.loadURL(launchURL)
  launchWindow.once('ready-to-show', () => {
    fadeInWindow(launchWindow)
  })
}
const closeLaunchWindow = () => {
  if (!launchWindow || launchWindow?.isDestroyed()) return
  launchWindow.close()
  launchWindow = null
}

// 初始化
module.exports.readyOpenWindow = async function () {
  await app.whenReady()

  commandLineArgs = parseCommandLineArgs()
  let { mode, projectId = '0', pageId = '', screenType } = commandLineArgs

  // 运行模式
  if (mode === 'running') {
    let visionIndex = index.replace(
      '?',
      // 后端判断运行模式，且必须是第一个
      '?vision&'
    )

    /** 窗口列表，默认一个
     * @type {ReturnType<typeof parseCustomScreen>} */
    let windows = [
      {
        pageId,
        mode: commandLineArgs[screenType], // 页面适配模式
        screens: [], // 窗口跨显示器
      },
    ]

    // 多屏（多个窗口）
    if (screenType === 'customScreen') {
      // 忽略没配置完的
      windows = parseCustomScreen(commandLineArgs.customScreen).filter(
        (item) => item.screens.length && item.pageId
      )
    }

    windows.forEach((item) => {
      const url = new URL(visionIndex)
      url.hash = `/running/project/${projectId}/page/${item.pageId}`
      url.searchParams.set('screenMode', screenType)
      url.searchParams.set('adaptiveMode', item.mode)
      url.searchParams.set('screens', JSON.stringify(item.screens))

      createMainWindow({
        mode,
        url: url.toString(),
      })
    })
  }
  // 编辑模式
  else {
    createMainWindow(
      { mode, url: index },
      {
        icon: EDITING_ICO,
      }
    )
  }

  showLaunchWindow()
}

// window.open
app.on('web-contents-created', (e, web) => {
  web.setWindowOpenHandler((details) => {
    let { url } = details
    const urlObj = new URL(url)

    let urlWindowOptions = {}
    let winOptionsParams = urlObj.searchParams.get('winOptions')
    if (winOptionsParams) {
      try {
        urlWindowOptions = JSON.parse(winOptionsParams)
      } catch (error) {}
    }

    let isEditing = /editing/.test(url)
    const icon = isEditing ? EDITING_ICO : RUNNING_ICO

    let options = mergeCommonWindowOptions(
      {
        icon,
        title: 'open',
      },
      urlWindowOptions
    )

    return {
      action: 'allow',
      overrideBrowserWindowOptions: options,
      outlivesOpener: !true,
    }
  })
})

app.on('browser-window-created', (e, win) => {
  // 避免闪烁
  if (win.title === 'open') {
    win.setOpacity(0)
    win.maximize()
    setTimeout(() => {
      win.setOpacity(1)
      win.show()
    }, 300)
  }
})
