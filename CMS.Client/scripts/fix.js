const { session, app } = require('electron')
app.whenReady().then(() => {
  session.defaultSession.on('will-download', (event, item) => {
    const fileName = item.getFilename()
    const fileType = fileName.slice(fileName.lastIndexOf('.') + 1)
    item.setSaveDialogOptions({
      filters: [{ name: `${fileType} File`, extensions: [fileType] }],
    })
  })
})

app.whenReady().then(() => {
  session.defaultSession.webRequest.onHeadersReceived(
    { urls: ['*://*/*'] },
    (details, callback) => {
      callback({
        responseHeaders: {
          ...details.responseHeaders,
          'Document-Policy': 'include-js-call-stacks-in-crash-reports',
        },
      })
    }
  )
})
