const { parseCommandLineArgs } = require('./utils.js')
const config = require('../config.js')

// 本地配置
try {
  Object.assign(config, require('../config.local.js'), {
    _local: true,
  })
} catch (error) {}

// 命令行参数
const args = parseCommandLineArgs()
Object.assign(config, args)

module.exports = config
