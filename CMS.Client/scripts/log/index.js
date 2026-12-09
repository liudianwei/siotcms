const config = require('../config')
if (config.logEnabled) {
  require('./logger')
  require('./report')
}
