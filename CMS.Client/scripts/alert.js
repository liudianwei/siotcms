const { dialog, app } = require('electron')

global.alert = function (string) {
  app.whenReady().then(() => {
    dialog.showMessageBox({
      message: String(string),
    })
  })
}
