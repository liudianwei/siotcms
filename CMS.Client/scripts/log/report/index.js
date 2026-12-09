const { app } = require('electron')
const config = require('../../config.js')

// 启用
if (config.reportErrorEnabled && app.isPackaged) {
  require('./on.js')
}
