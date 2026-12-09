const { app, BrowserWindow, ipcMain: ipc } = require('electron')
require('./ipc.deprecated')

// 最小化
ipc.on('window-min', function ({ sender: web }) {
  const win = BrowserWindow.fromWebContents(web)
  if (!win) return

  win.minimize()
})

// 关闭
ipc.on('window-close', function ({ sender: web }) {
  const win = BrowserWindow.fromWebContents(web)
  if (!win) return

  win.close()
})

// 关机
ipc.on('shutdown', function (e, seconds = 60) {
  // 关机
  try {
    require('child_process').execSync(`shutdown -a`)
  } catch (error) {}
  require('child_process').execSync(`shutdown -s -t ${seconds}`)

  // 关闭 app
  app.quit()
})

/**
 * 执行
 * function({event, electron, require}, ...args){ '...' }
 */
ipc.handle('invoke', function (event, code, ...args) {
  let rs

  const fn = Function(`
    return (${code})(...arguments)
  `)
  rs = fn(
    {
      event,
      electron: require('electron'),
      require: require,
    },
    ...args
  )

  return rs
})
