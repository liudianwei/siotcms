const { BrowserWindow, Menu, MenuItem } = require('electron')

const menu = new Menu()

menu.append(
  new MenuItem({
    label: '<-',
    type: 'normal',
    accelerator: 'Alt+Left',
    click: () => {
      BrowserWindow.getFocusedWindow()?.webContents.goBack()
    },
  })
)
menu.append(
  new MenuItem({
    label: '->',
    type: 'normal',
    accelerator: 'Alt+Right',
    click: () => {
      BrowserWindow.getFocusedWindow()?.webContents.goForward()
    },
  })
)
menu.append(
  new MenuItem({
    label: 'F12',
    role: 'toggleDevTools',
    accelerator: 'F12',
    click: () => {
      BrowserWindow.getFocusedWindow()?.webContents.toggleDevTools()
    },
  })
)
menu.append(
  new MenuItem({
    label: 'Ctrl+R',
    role: 'forceReload',
    accelerator: 'Ctrl+R',
    click: () => {
      BrowserWindow.getFocusedWindow()?.webContents.reload()
    },
  })
)
menu.append(
  new MenuItem({
    label: 'Ctrl+B',
    type: 'normal',
    accelerator: 'Ctrl+B',
    click: () => {
      const url = BrowserWindow.getFocusedWindow()?.webContents.getURL()

      if (url) {
        require('child_process').exec(`start "" "${url}"`)
      }
    },
  })
)
menu.append(
  new MenuItem({
    label: 'Ctrl+W',
    type: 'normal',
    accelerator: 'Ctrl+W',
    click: () => {
      const w = BrowserWindow.getFocusedWindow()

      if (w) {
        w.close()
      }
    },
  })
)
menu.append(
  new MenuItem({
    label: 'F11',
    type: 'normal',
    accelerator: 'F11',
    click: () => {
      const w = BrowserWindow.getFocusedWindow()

      if (!w?.isFullScreen()) {
        w?.setFullScreen(true)
      } else {
        w?.setFullScreen(false)
      }
    },
  })
)

Menu.setApplicationMenu(menu)
