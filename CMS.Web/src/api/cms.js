import { http } from './client';

export const authApi = {
  login: (payload) => http.post('/api/v1/auth/login', payload),
  logout: () => http.post('/api/v1/auth/logout'),
  getAuthInfo: () => http.get('/api/v1/auth/info'),
  getCurrentUser: () => http.get('/api/v1/authority/user/current'),
  listUsers: (params) => http.get('/api/v1/authority/user', params),
  listRoles: (params) => http.get('/api/v1/authority/role', params),
};

export const systemApi = {
  getAbout: () => http.get('/api/v1/info/Version'),
  getBase: () => http.get('/api/v1/info/Ready'),
  getStorage: () => http.get('/api/v1/info/AppMode'),
  getPlugins: () => http.get('/api/v1/plugin'),
  getServiceStatus: () => http.get('/api/v1/info/Ready'),
  getGeneralSettings: () => http.get('/api/v1/settings/getall'),
  saveGeneralSettings: (data) => http.post('/api/v1/settings/setall', data),
  getLanguages: () => http.get('/api/v1/multiplelanguage/languagelist'),
};

export const projectApi = {
  list: (params) => http.get('/api/v1/project/node/tree', params),
  getTree: (params) => http.get('/api/v1/project/node/tree', params),
  getNode: (params) => http.get('/api/v1/project/node', params),
  createNode: (data) => http.post('/api/v1/project/node', data),
  updateNode: (data) => http.post('/api/v1/project/node/updatenode', data),
  deleteNodes: (ids) => http.post('/api/v1/project/node/deletenodes', ids),
  getServiceState: (params) => http.get('/api/v1/project/service', params),
  startService: (data) => http.post('/api/v1/project/service/start', data),
  stopService: (data) => http.post('/api/v1/project/service/stop', data),
  getGlobalParams: (params) => http.get('/api/v1/globalparameter', params),
};

export const variableApi = {
  getTunnelTree: (params) => http.get('/api/v1/variable/tunnel/tree', params),
  query: (data) => http.post('/api/v1/variable/query', data),
  getValuesRaw: (data) => http.post('/api/v1/variable/getvaluesraw', data),
  setValues: (data) => http.post('/api/v1/variable/setvalues', data),
  getRefTypes: () => http.get('/api/v1/variable/reftype/tree'),
};

export const alarmApi = {
  getFolderTree: (params) => http.get('/api/v1/alarmfolder/gettree', params),
  queryPoints: (data) => http.post('/api/v1/alarmpoint/query', data),
  addPoint: (data) => http.post('/api/v1/alarmpoint/add', data),
  updatePoint: (data) => http.post('/api/v1/alarmpoint/update', data),
  deletePoints: (data) => http.post('/api/v1/alarmpoint/delete', data),
  queryLevels: (params) => http.get('/api/v1/alarmlevel/query', params),
  queryTypeGroups: (params) => http.get('/api/v1/alarmtypegroup/query', params),
  queryRecordConfig: (params) => http.get('/api/v1/alarmrecordconfig/query', params),
};

export const dataApi = {
  getConfigTree: (params) => http.get('/api/v1/dataconfig/tree', params),
  queryData: (data) => http.post('/api/v1/data/query', data),
  aggregateData: (data) => http.post('/api/v1/data/aggregate', data),
  getHistoryTree: (params) => http.get('/api/v1/historicarchive/tree', params),
  getArchiveSetting: (params) => http.get('/api/v1/historicarchive/var/archivesetting', params),
  getCurveGroups: (params) => http.get('/api/v1/trend/curvegroup', params),
  getConnectionTree: (params) => http.get('/api/v1/interconnection/dbconnectionitem/tree', params),
  getMainConnectionTree: (params) => http.get('/api/v1/connection/tree', params),
};

export const scriptApi = {
  getNodeTree: (params) => http.get('/api/v1/scripts/node/tree', params),
  getNodeRange: (params) => http.get('/api/v1/scripts/node/range', params),
  discoverAll: () => http.get('/api/v1/scripts/discover/all'),
  listExecuting: () => http.get('/api/v1/scripts/executing/list'),
  executeCommand: (data) => http.post('/api/v1/scripts/executing/commands', data),
  formatCode: (data) => http.post('/api/v1/scripts/LexicalAnalysis/FormatCode', data),
  getDiagnostics: (data) => http.post('/api/v1/scripts/LexicalAnalysis/GetDiagnostics', data),
};

export const viewApi = {
  getTree: (params) => http.get('/api/v1/view/node/tree', params),
  getHome: (params) => http.get('/api/v1/view/home', params),
  getNode: (params) => http.get('/api/v1/view/node', params),
  saveNode: (data) => http.post('/api/v1/view/node', data),
  getGallery: (params) => http.get('/api/v1/view/asset/gallery/struct', params),
  getPeripherals: (params) => http.get('/api/v1/view/peripheral/status', params),
  getLanguages: (params) => http.get('/api/v1/multiplelanguage/languagelist', params),
};

export const spcApi = {
  getControlChart: (data) => http.post('/api/v1/spc/control-chart', data),
  getRunChart: (data) => http.post('/api/v1/spc/run-chart', data),
  getCapabilityHistogram: (data) => http.post('/api/v1/spc/capability-histogram', data),
  getIntervalChart: (data) => http.post('/api/v1/spc/interval-chart', data),
};

export const formulaApi = {
  getAllSets: (params) => http.get('/api/v1/projectformulaset/get-all', params),
  createSet: (data) => http.post('/api/v1/projectformulaset/create', data),
  updateSet: (data) => http.post('/api/v1/projectformulaset/update', data),
  saveFormula: (data) => http.post('/api/v1/projectformulaset/formula/save', data),
  getAllRuntimeNames: (params) => http.get('/api/v1/runtimeformula/name/get-all', params),
  createRuntime: (data) => http.post('/api/v1/runtimeformula/create', data),
  saveIngredients: (data) => http.post('/api/v1/runtimeformula/ingredient/save', data),
};

export const logApi = {
  getLoginLogs: (params) => http.get('/api/v1/log/loginlog', params),
  getDeviceLogs: (params) => http.get('/api/v1/log/devicelog', params),
  getModuleLogs: (params) => http.get('/api/v1/log/modulelog', params),
  getServerLogOptions: () => http.get('/api/v1/serverlog/options'),
};
