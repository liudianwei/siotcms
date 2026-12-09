const nodeJSEvents = require('node:events')
const { app, powerMonitor } = require('electron')
const { events: logEvents } = require('./events.js')
const { parseCommandLineArgs, useOn } = require('../../utils.js')
const config = require('../../config.js')

nodeJSEvents.defaultMaxListeners = 500

// start
console.info(
  '[start]',
  Array(10).join('\n'),
  `\n${Array(100).join('🚀')}`,
  Array(10).join('\n')
)

// info
console.info('__dirname', __dirname)
console.info('process.argv', process.argv)
console.info('commandLineArgs', parseCommandLineArgs())
console.info('config', config)

// process error
process.on('uncaughtException', function (error) {
  console.error(`uncaughtException ${error.stack || error}`)
})
process.on('unhandledRejection', function (reason) {
  // @ts-ignore
  console.error(`unhandledRejection ${reason.stack || reason}`)
})

// app
for (const [type, logType] of Object.entries(logEvents.app)) {
  useOn(app, type, (event, ...args) => {
    let _args = []
    // error 打印详细信息
    if (logType === 'error') {
      _args = args
    }
    console[logType]('[app]', `[${type}]`, ..._args)
  })
}

// browserWindow
app.on('browser-window-created', (event, window) => {
  for (const [type, logType] of Object.entries(logEvents.browserWindow)) {
    useOn(
      window,
      type,
      (event, ...args) => {
        console[logType](
          `[browserWindow ${!window.isDestroyed() && window.id}]`,
          `[${type}]`,
          ...args
        )
      },
      'closed'
    )
  }
})

// webContents
app.on('web-contents-created', (event, webContents) => {
  for (const [type, logType] of Object.entries(logEvents.webContents)) {
    useOn(
      webContents,
      type,
      (event, ...args) => {
        console[logType](
          `[webContents ${!webContents.isDestroyed() && webContents.id}]`,
          `[${type}]`,
          ...args
        )
      },
      'destroyed'
    )
  }

  // h5 console-message
  useOn(
    webContents,
    'console-message',
    (event, ...args) => {
      let logType =
        {
          0: 'debug',
          1: 'log',
          2: 'warn',
          3: 'error',
        }[args[0]] || 'log'

      console[logType](
        `[webContents ${!webContents.isDestroyed() && webContents.id}]`,
        '[console-message]',
        // 整体是个字符串，对象参数只会显示 [object Object]
        args[1],
        `${args[3]}:${args[2]}`
      )
    },
    'destroyed'
  )

  // unresponsive
  useOn(
    webContents,
    'unresponsive',
    async (event, ...args) => {
      const callStack = await webContents.mainFrame.collectJavaScriptCallStack()
      console.warn('[unresponsiveCallStack]\n', callStack)
    },
    'destroyed'
  )
})

// powerMonitor
for (const [type, logType] of Object.entries(logEvents.powerMonitor)) {
  useOn(powerMonitor, type, (event, ...args) => {
    console[logType]('[powerMonitor]', `[${type}]`, ...args)
  })
}
