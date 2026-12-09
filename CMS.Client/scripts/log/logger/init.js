const logger = require('electron-log')
const config = require('../../config.js')
const { execSync } = require('child_process')
const { EXE_PATH } = require('../../utils.js')
const fs = require('fs')

// console => logger
console.debug = logger.debug
console.log = logger.info // logger.log // remote pass?
console.info = logger.info
console.warn = logger.warn
console.error = logger.error

logger.transports.console.format =
  '[{y}-{m}-{d} {h}:{i}:{s}.{ms}] [{level}] {text}'

// => file
logger.transports.file.level = 'silly'
logger.transports.file.maxSize = 1048576 * config.logFileMaxSize
logger.transports.file.format = logger.transports.console.format
logger.transports.file.fileName = ''
let hasDeleteExpiredLog = false
logger.transports.file.resolvePathFn = (variables) => {
  const logDir = variables.libraryDefaultDir

  // 删除过期日志文件
  if (!hasDeleteExpiredLog) {
    hasDeleteExpiredLog = true

    try {
      const files = fs.readdirSync(logDir)
      const oneMonthAgo = new Date()
      oneMonthAgo.setDate(oneMonthAgo.getDate() - config.logFileMaxDays)

      files.forEach((file) => {
        const filePath = `${logDir}/${file}`
        const stats = fs.statSync(filePath)

        if (stats.mtime < oneMonthAgo) {
          fs.unlinkSync(filePath)
        }
      })
    } catch (error) {
      console.error(error)
    }
  }

  // 日志文件路径
  const dateString = new Date()
    .toLocaleDateString('zh-CN', {
      year: 'numeric',
      month: '2-digit',
      day: '2-digit',
    })
    .replace(/[-/ :]/g, '')
  return `${logDir}/${dateString}.client.log`
}

try {
  const cmsLogsDir = EXE_PATH('../../../logs')
  const cmsLogsClientDir = EXE_PATH('../../../logs/client')
  if (fs.existsSync(cmsLogsDir)) {
    if (!fs.existsSync(cmsLogsClientDir)) {
      console.log(`mklink /j "${cmsLogsClientDir}" "%appdata%\\cms2\\logs"`)
      execSync(`mklink /j "${cmsLogsClientDir}" "%appdata%\\cms2\\logs"`)
      console.log('[mklink] cmsLogsClientDir success')
    } else {
      console.log('[mklink] cmsLogsClientDir exists')
    }
  } else {
    console.warn('[mklink] cmsLogsDir not exists')
  }
} catch (error) {
  console.error(error)
}
