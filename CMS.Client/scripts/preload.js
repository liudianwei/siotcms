const electron = require('electron')
const { ipcRenderer } = electron

const bridge = {
  electron,
  invoke(fn, ...args) {
    return ipcRenderer?.invoke('invoke', fn.toString(), ...args)
  },
}

try {
  const { contextBridge } = electron

  contextBridge.exposeInMainWorld('bridge', bridge)
} catch (error) {
  // @ts-ignore
  window.electron = electron
  // @ts-ignore
  window.bridge = bridge
}
