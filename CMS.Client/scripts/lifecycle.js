const { app, BrowserWindow } = require('electron')
const config = require('../config')
const { parseCommandLineArgs } = require('./utils')
const { readyOpenWindow } = require('./browserWindow')

// commandLine
const commandLineSwitches = config.commandLineSwitches
const commandLineMap = parseCommandLineArgs(commandLineSwitches)
for (const key in commandLineMap) {
  const value = commandLineMap[key]
  if (value === '') {
    app.commandLine.appendSwitch(key)
  } else {
    app.commandLine.appendSwitch(key, value)
  }
}

// 单例应用
const firstInstance = app.requestSingleInstanceLock()
if (!firstInstance && app.isPackaged) {
  console.log('!first', 'app.exit()')
  app.exit()
} else {
  app.on('second-instance', () => {
    const wins = BrowserWindow.getAllWindows()
    const win = wins[0]

    if (!win) {
      console.error('!win', 'app.exit()')
      app.exit(1)
      return
    }

    win.minimize()
    win.restore()
    win.focus()
  })
}

// 打开窗口
if (firstInstance) {
  readyOpenWindow()
}

// 退出。有退出后进程仍存在的情况，通过多种方式确保
function quitApp() {
  setTimeout(() => {
    console.log('[quitApp]', 'app.quit()')
    app.quit()
  })
  setTimeout(() => {
    console.log('[quitApp]', 'app.exit()')
    app.exit()
  })
  setTimeout(() => {
    console.log('[quitApp]', 'process.exit()')
    process.exit()
  })
}
app.on('window-all-closed', function () {
  quitApp()
  setInterval(quitApp, 1000)
})
