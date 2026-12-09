const os = require('node:os')
const lark = require('@larksuiteoapi/node-sdk')
const { getVersions, getIP } = require('../../utils')
const config = require('../../../config')
const { app } = require('electron')

const [reportAppId = '', reportAppSecret = ''] = (
  config.reportErrorKey1 || ''
).split('$')
const [reportAppToken = '', reportTableId = ''] = (
  config.reportErrorKey2 || ''
).split('$')
const hasReportConfig = Boolean(
  config.reportErrorEnabled &&
    reportAppId &&
    reportAppSecret &&
    reportAppToken &&
    reportTableId
)

const client = hasReportConfig
  ? new lark.Client({
      appId: reportAppId,
      appSecret: reportAppSecret,
      disableTokenCache: false,
      logger: {
        error() {},
        warn() {},
        info() {},
        debug() {},
        trace() {},
      },
    })
  : null
const bitable = client?.bitable

const commonPreload = {
  path: {
    app_token: reportAppToken,
    table_id: reportTableId,
  },
}

/** 序列化对象 */
function serialize(object) {
  if (typeof object !== 'object') {
    return String(object)
  }

  const cache = new WeakMap()
  try {
    return JSON.stringify(
      object,
      (key, value) => {
        if (cache.get(value)) return {}

        if (value instanceof Object) {
          cache.set(value, true)
        }

        return value
      },
      '  '
    )
  } catch (error) {
    return `${object}: ${error}`
  }
}

/** 数据转为字段，非数字则序列化 */
function dataToFields(data = {}) {
  /**@type {{[key:string]:any}} */
  const fields = {}

  for (const fieldName in data) {
    const value = data[fieldName]
    if (typeof value !== 'number') {
      fields[fieldName] = serialize(value)
    } else {
      fields[fieldName] = value
    }
  }

  return fields
}

/** 查询现有字段 */
async function fetchFields() {
  const fieldListRes = await bitable.appTableField.list({
    ...commonPreload,
  })
  const fieldList = fieldListRes.data?.items || []

  return fieldList
}

/** 创建字段 */
async function createField(fieldName, fieldType = 1) {
  return await bitable.appTableField.create({
    ...commonPreload,
    data: {
      field_name: fieldName,
      type: fieldType, // string:1, number:2
    },
  })
}

/** 以 data 的键创建字段，值判断类型 */
async function createFields(data = {}) {
  const fieldList = await fetchFields()
  const fields = dataToFields(data)

  for (const fieldName in fields) {
    if (!fieldList.find((f) => f.field_name === fieldName)) {
      const fieldType = typeof fields[fieldName] === 'number' ? 2 : 1
      await createField(fieldName, fieldType)
    }
  }
}

/** 查询记录
 * @param {{error:string, [key:string]:*}} where
 * @returns
 */
async function searchRecord(where) {
  return await client.bitable.appTableRecord.search({
    ...commonPreload,
    params: {
      page_size: 1,
    },
    data: {
      field_names: [],
      filter: {
        conjunction: 'and',
        conditions: Object.keys(where).map((key) => {
          return {
            field_name: key,
            operator: 'is',
            value: [where[key]],
          }
        }),
      },
      automatic_fields: false,
    },
  })
}

/** 新建记录 */
async function createRecord(data = {}) {
  const fields = dataToFields(data)

  return await bitable.appTableRecord.create({
    ...commonPreload,
    data: {
      fields,
    },
  })
}

/** 更新记录 */
async function updateRecord(recordId, data = {}) {
  const fields = dataToFields(data)

  return await bitable.appTableRecord.update({
    path: {
      ...commonPreload.path,
      record_id: recordId,
    },
    data: {
      fields,
    },
  })
}

/** 新增或 count + 1 */
async function saveRecord(data = {}) {
  const searchRes = await searchRecord({
    error: data.error,
    // version: data.version,
  })
  const item0 = searchRes.data?.items?.[0]

  if (item0) {
    const recordId = item0.record_id
    const count = Number(item0.fields.count) || 1
    return updateRecord(recordId, { ...data, count: count + 1 })
  } else {
    return createRecord({ ...data, count: 1 })
  }
}

/** 根据【创建时间】字段最旧删除 100 条 */
async function deleteOldRecords() {
  const oldRecordList = await bitable.appTableRecord.search({
    ...commonPreload,
    params: {
      page_size: 100,
    },
    data: {
      sort: [
        {
          field_name: '创建时间',
          desc: false,
        },
      ],
    },
  })
  await bitable.appTableRecord.batchDelete({
    ...commonPreload,
    data: {
      // @ts-ignore
      records: oldRecordList.data?.items?.map((e) => e.record_id) || [],
    },
  })
}

/** 保存日志，自动创建字段，超过数量限制删除旧记录，重试 */
async function saveLog(data = {}, retryTimes = 0) {
  try {
    const recordCreateRes = await saveRecord(data)

    if (recordCreateRes.msg === 'FieldNameNotFound') {
      await createFields({ ...data, count: 0 })
      await saveRecord(data)
    }

    if (recordCreateRes.msg === 'RecordExceedLimit') {
      await deleteOldRecords()
      await saveRecord(data)
    }
  } catch (error) {
    if (retryTimes >= 1) {
      logUnusable = true
      console.warn('report saveLog error')
    } else {
      await new Promise((r) => setTimeout(r, 5000))
      saveLog(data, retryTimes + 1)
    }
  }
}

let logUnusable = false
let p = Promise.resolve()
const DEBUG = false

/** 保存日志
 * @param {{error:string,version:string,info:*}} data
 */
async function log(data) {
  if (!hasReportConfig) return
  if (DEBUG) {
    console.debug(data)
    return
  }
  if (logUnusable) return
  await p
  p = saveLog(data).catch()
  await p
}

/** 日志缓存，只报一次
 * @type {{[error:string]:1}}
 */
const logCache = {}

/** 记录错误 */
function logError(error, extra = {}) {
  error = String(error?.stack || error?.message || error)

  // ?t=xxx  =>  ?t=*
  error = error.replace(/([\?&]t)=(\w+)/, '$1=*')

  // appPath => **
  error = error.replace(
    RegExp(app.getAppPath().replace(/[\\]/g, '\\$&'), 'g'),
    '**'
  )

  // once
  if (logCache[error]) return
  if (Object.keys(logCache).length > 1000)
    delete logCache[Object.keys(logCache)[0]]
  logCache[error] = 1

  log({
    error,
    version: getVersions().version,
    info: {
      ip: getIP(),
      appPath: app.getAppPath(),
      os_platform: os.platform(),
      os_username: os.userInfo().username,
      os_hostname: os.hostname(),
      ...extra,
    },
  })
}

module.exports = {
  logError,
}
