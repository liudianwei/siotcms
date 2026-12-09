const { app, ipcMain } = require('electron')
const { logError } = require('./utils')
const { useOn } = require('../../utils')

// process error
process.on('uncaughtException', function (error) {
  logError(`electron ${error.stack || error}`)
})
process.on('unhandledRejection', function (reason) {
  // @ts-ignore
  logError(`electron ${reason.stack || reason}`)
})

// app error
app.on('render-process-gone', (event, wc, details) => {
  logError(`electron Error: render-process-gone ${JSON.stringify(details)}`, {
    url: wc.getURL(),
  })
})
app.on('child-process-gone', (event, details) => {
  logError(`electron Error: child-process-gone ${JSON.stringify(details)}`)
})

// webContents error
app.on('web-contents-created', (event, wc) => {
  useOn(
    wc,
    'did-fail-load',
    (event, code, desc, url) => {
      logError(`electron Error: did-fail-load ${code} ${desc} ${url}`)
    },
    'destroy'
  )
})

// h5 error
ipcMain.on('logH5Error', (event, error) => {
  logError(error)
})
app.on('web-contents-created', (event, wc) => {
  wc.executeJavaScript(
    `(${() => {
      ~(() => {
        // @ts-ignore
        const electron = window.electron
        if (!electron) return
        const { ipcRenderer } = electron

        function errorHandler(e) {
          ipcRenderer.send(
            'logH5Error',
            `${
              e.error?.stack ||
              (e.message &&
                e.message.replace(/^Uncaught\s+/, '') +
                  `\n    at ${e.filename}:${e.lineno}:${e.colno}`) ||
              e.reason?.stack ||
              e.reason ||
              (e.target instanceof Element &&
                `Element Error: ${e.target.src}` +
                  `\n    ${e.target.outerHTML}` +
                  (function loop(el) {
                    if (!(el instanceof Element)) return ''
                    return (
                      `\n    at ${el.localName}` +
                      `${el.id ? '#' + el.id : ''}` +
                      `${[...el.classList].map((e) => '.' + e).join('')}` +
                      loop(el.parentNode)
                    )
                  })(e.target)) ||
              e
            }`
          )
        }

        addEventListener('error', errorHandler, true)
        addEventListener('unhandledrejection', errorHandler, true)
        addEventListener('messageerror', errorHandler, true)
      })()
    }})()`
  )
})
