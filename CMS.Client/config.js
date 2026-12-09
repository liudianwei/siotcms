const config = {
  /** 页面地址，支持 file:/// ；为空等于 {@link config.baseURL}*/
  index: '',
  /** 接口地址 */
  baseURL: 'http://127.0.0.1:18000',
  /** 页面加载异常重试次数 */
  indexLoadErrorRetryCount: 5,
  /** 页面加载异常重试延时 */
  indexLoadErrorRetryDelay: 5 * 1000,
  /** 启动页地址 */
  launchIndex: '../../../../host/wwwroot/index.html?launch',
  /** 日志开关 */
  logEnabled: true,
  /** 日志文件最大值 MB */
  logFileMaxSize: 1024,
  /** 日志文件最长保留时间 天 */
  logFileMaxDays: 14,
  /** 异常报告启用（未配置 key 时默认关闭，可通过环境变量或 config.local.js 开启） */
  reportErrorEnabled: Boolean(
    process.env.CMS_REPORT_ERROR_KEY1 && process.env.CMS_REPORT_ERROR_KEY2
  ),
  /** 异常报告 key1（appId$appSecret，请通过 CMS_REPORT_ERROR_KEY1 或 config.local.js 配置） */
  reportErrorKey1: process.env.CMS_REPORT_ERROR_KEY1 || '',
  /** 异常报告 key2（app_token$table_id，请通过 CMS_REPORT_ERROR_KEY2 或 config.local.js 配置） */
  reportErrorKey2: process.env.CMS_REPORT_ERROR_KEY2 || '',
  /** 定时检测间隔 */
  watchDogInterval: 3 * 1000,
  /** 定时日志间隔 */
  watchDogLogInterval: 60 * 1000,
  /** 最大关闭开发者工具内存 MB */
  watchDogCloseDevToolsMemory: 3000,
  /** 最大重载内存阈值 MB */
  watchDogReloadMemory: 0,
  /** 无响应进程重启等待时间 */
  watchDogUnresponsiveRestartDelay: 10000,
  /** 内核命令行参数 */
  commandLineSwitches: `
    --js-flags="--expose-gc"
    --disable-renderer-backgrounding
    --disable-background-timer-throttling
    --disable-backgrounding-occluded-windows
    --touch-events
    --ignore-certificate-errors
    --enable-features=DocumentPolicyIncludeJSCallStacksInCrashReports
  `,
}
module.exports = config
