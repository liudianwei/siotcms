/**
 * 不再使用的 ipc 通信，转移至这里
 * 短时间内不删除，以兼容旧版本 web
 */

const { dialog, BrowserWindow, shell, ipcMain: ipc } = require('electron')
const fs = require('fs')
const request = require('http')
const config = require('../config.js')
let baseURL = config.server

/** @deprecated 打开文件 */
ipc.on('getFilePath', function ({ sender: web }, { title, type, filerName }) {
  const win = BrowserWindow.fromWebContents(web)
  if (!win) return

  const res = dialog.showOpenDialogSync(win, {
    title: title,
    // 选择文件
    filters: [{ name: filerName, extensions: [type] }],
  })
  if (res !== undefined) {
    web.send('setFilePath', res)
  }
})

/** @deprecated */
ipc.on('saveVarFiles', async function ({ sender: web }, fileList) {
  const win = BrowserWindow.fromWebContents(web)
  if (!win) return

  const rs = dialog.showOpenDialogSync(win, {
    title: '请选择保存路径',
    properties: ['openDirectory'],
  })
  if (rs !== undefined) {
    const writeUrl = rs
    for (const file of fileList) {
      request.get(baseURL + file.url, (res) => {
        const writeStream = fs.createWriteStream(writeUrl + '/' + file.name)
        res.pipe(writeStream)
      })
    }
    shell.openPath(rs[0]) // 下载成功后打开文件所在文件夹
    web.send('saveVarFileSuccess')
  }
})

/** @deprecated 改api请求地址 */
ipc.on('changeurlconfig', function (url) {
  // --
})

/** @deprecated 打开目录 */
ipc.on('openPath', async function (event, pathString) {
  let isHas = fs.existsSync(pathString)
  if (!isHas) {
    dialog.showErrorBox('', '文件不存在')
    return
  }
  shell.showItemInFolder(pathString)
})
