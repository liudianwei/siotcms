const { app, BrowserWindow, session } = require('electron')
const path = require('path')
const os = require('os')
const fs = require('fs')
const { exec } = require('child_process')
const { promisify } = require('util')
const execAsync = promisify(exec)

/** 以 app 路径拼接
 * @param {string} subPath
 */
function PATH(subPath) {
  if (subPath.startsWith('file:')) return subPath
  return path.join(app.getAppPath(), subPath)
}

/** 以 exe 路径拼接
 * @param {string} subPath
 */
function EXE_PATH(subPath) {
  if (subPath.startsWith('file:')) return subPath
  return path.join(app.getPath('exe'), subPath)
}

/**
 * 解析命令行参数
 * @param {string} string
 * @returns {{[key:string]:any}}
 */
function parseCommandLineArgs(string = process.argv.join(' ')) {
  const args = {}
  //           --key       =   value| "  str  \"        "
  const reg = /--([^\s=]+)(=)?((\S*)|["']((?:\\.|.)*?)['"])/g

  let m = string.matchAll(reg)
  for (const it of m) {
    const key = it[1]
    let value = it[3]

    // 'string' "string" true 1
    try {
      value = Function(`return ${value}`)()
    } catch (_) {
      // string
    }

    args[key] = value
  }

  return args
}

/**
 * 解析自定义屏幕配置
 * @param {string} str
 * @example
 * --customScreen='[{id:id_0,screens:[1],pageId:6,mode:auto},{id:id_1,screens:[2],pageId:31,mode:auto}]'
 * @returns {{pageId:number|string, screens:number[], mode:string}[]}
 */
function parseCustomScreen(str) {
  // 标准 json
  try {
    return JSON.parse(str)
  } catch {}

  // 非标准 json 字符串，转换成标准 json 字符串
  try {
    return JSON.parse(
      str
        // ++ 补上缺失的 ""
        .replace(/\w+/g, '"$&"')
        // -- 去掉上一步给数字补上""
        .replace(/"(\d+)"/g, '$1')
    )
  } catch {}

  return []
}

/** 返回本机 IP */
function getIP() {
  return Object.values(os.networkInterfaces())
    .flat(2)
    .find(
      (item) =>
        item?.family === 'IPv4' &&
        !item.internal &&
        !item.address.includes('127.0.0.1')
    )?.address
}

/** 注册事件，自动注销 */
function useOn(target, type, cb, offType) {
  target.on(type, cb)
  if (offType) {
    target.once(offType, () => target.off(type, cb))
  }
}

/** 数字对齐，左边补空格 */
function numberPad(number, minLength = 10) {
  number = Number(number)
  let string = String(number)
  let result = Number.isNaN(number) ? string : number.toFixed(2)
  return result.padStart(minLength, ' ')
}

/** 内存 MB 显示对齐 */
function memoryPad(memoryMB, minLength = 8) {
  return numberPad(memoryMB, minLength) + ' MB'
}

/** cpu % 显示对齐 */
function cpuPad(cpu, minLength = 6) {
  return numberPad(cpu, minLength) + ' %'
}

/** 获取版本号：服务端 */
function getVersionServer() {
  let version = ''

  //  windows: .../CMS Editor/version.json
  try {
    const versionContent = fs.readFileSync(
      __dirname + '/../../../../../version.json'
    )
    const json = JSON.parse(versionContent.toString())
    version = json.ProductVersion
  } catch {}

  // linux: TODO

  return version
}

/** 获取版本号：客户端 */
function getVersion() {
  return require('../package.json').version
}

/** 获取版本号：h5 */
function getVersionH5() {
  return versionH5
}
let versionH5 = ''
app.on('web-contents-created', (event, web) => {
  web.once('page-title-updated', async () => {
    let v = await web.executeJavaScript(`window.VERSION`)
    if (v) {
      versionH5 = v
    }
  })
})

/** 获取版本号：各端 */
function getVersions() {
  const versions = {
    server: getVersionServer(),
    client: getVersion(),
    h5: getVersionH5(),
    get version() {
      const version =
        versions.h5 ||
        (versions.server ? `${versions.server}(S)` : '') ||
        (versions.client ? `${versions.client}(C)` : '') ||
        'X'

      return version
    },
  }
  return versions
}

/** 获取 cpu 内存 使用量 */
function getCpuMemory() {
  const metrics = app.getAppMetrics()

  const cpu = metrics
    .map((m) => m.cpu.percentCPUUsage)
    .reduce((a, c) => c + a, 0)
  const memory =
    metrics.map((m) => m.memory.workingSetSize).reduce((a, c) => c + a, 0) /
    1024

  return {
    /** % */
    cpu,
    /** MB */
    memory,
  }
}

/** 获取进程使用情况列表
 * @returns {Promise<Array<{pid:number, name:string, cpu:number, memory:number, command:string}>>}
 */
async function getProcessUsageList() {
  try {
    let processes = []

    if (process.platform === 'win32') {
      const cmd =
        'wmic process get ProcessId,Name,CommandLine,WorkingSetSize /format:list'
      const { stdout } = await execAsync(cmd, { encoding: 'buffer' })
      const decoder = new TextDecoder('gbk')
      const output = decoder.decode(stdout)

      // 解析 list 格式输出
      function parseList(output) {
        return output.split(/(?:\r*\n){3,}/).map((block) => {
          const obj = {}
          block.split(/(?:\r*\n){1,}/).forEach((line) => {
            const [key, ...values] = line.split('=')
            obj[key.trim()] = values.join('=').trim()
          })
          return obj
        })
      }

      const processList = parseList(output)

      processes = processList
        .filter((p) => p.Name && p.ProcessId)
        .map((p) => {
          return {
            pid: Number(p.ProcessId),
            name: p.Name,
            command: p.CommandLine || '',
            memory: p.WorkingSetSize / 1024 / 1024,
          }
        })
    } else {
      // Linux系统: 使用 ps 命令
      const { stdout } = await execAsync(
        'ps -eo pid,comm,pcpu,rss,args --no-headers'
      )

      processes = stdout
        .trim()
        .split('\n')
        .filter((line) => line.trim())
        .map((line) => {
          const [pid, name, cpu, rss, ...args] = line.trim().split(/\s+/)
          return {
            pid: Number(pid),
            name: name,
            command: args.join(' '),
            cpu: Number(cpu),
            memory: Number(rss) / 1024,
          }
        })
    }

    return processes
      .filter(
        (p) => p.name && p.name !== '_Total' && p.name !== 'System Idle Process'
      )
      .sort((a, b) => b.memory - a.memory)
  } catch (error) {
    console.error('获取进程列表失败:', error)
    return []
  }
}

// 计算请求数量
let requestCount = 0
app.whenReady().then(() => {
  session.defaultSession.webRequest.onBeforeRequest((details, callback) => {
    requestCount++
    callback({})
  })

  session.defaultSession.webRequest.onCompleted(() => {
    requestCount--
  })

  session.defaultSession.webRequest.onErrorOccurred(() => {
    requestCount--
  })
})
/** 返回当前请求数量 */
function getRequestCount() {
  return requestCount
}

/** 触发垃圾回收 */
function forceGC() {
  try {
    BrowserWindow.getAllWindows().forEach(async (w) => {
      await w.webContents.executeJavaScript(`
      window.gc?.()
      `)
    })
    global.gc?.()
  } catch (error) {}
}

/** 刷新所有窗口 */
function reloadAllBrowserWindows() {
  BrowserWindow.getAllWindows().forEach(async (w) => {
    w.webContents.reload()
  })
}

/** 安全的序列化 */
function stringify(value, indent = '  ') {
  const cache = new WeakSet()

  return JSON.stringify(
    value,
    (key, value) => {
      if (value && typeof value == 'object') {
        if (cache.has(value)) {
          return '[Circular]'
        }
        cache.add(value)
      }

      return value
    },
    indent
  )
}

/**
 * 窗口淡入
 * @param {BrowserWindow} win
 * @returns
 */
function fadeInWindow(win) {
  const { promise, resolve } = Promise.withResolvers()

  win.setOpacity(0)
  win.show()
  const duration = 300
  const interval = 10
  let opacity = 0
  const timer = setInterval(() => {
    opacity += interval / duration
    if (opacity >= 1) {
      clearInterval(timer)
      opacity = 1
      resolve(opacity)
    }
    win.setOpacity(opacity)
  }, interval)

  return promise
}

module.exports = {
  PATH,
  EXE_PATH,
  parseCommandLineArgs,
  parseCustomScreen,
  getIP,
  useOn,
  numberPad,
  memoryPad,
  cpuPad,
  getVersion,
  getVersions,
  getCpuMemory,
  getProcessUsageList,
  getRequestCount,
  forceGC,
  reloadAllBrowserWindows,
  stringify,
  fadeInWindow,
}
