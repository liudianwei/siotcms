import { createRouter, createWebHashHistory } from 'vue-router';
import HomeView from '../views/HomeView.vue';
import LoginView from '../views/LoginView.vue';
import ProjectEditorLayout from '../views/ProjectEditorLayout.vue';
import RunningView from '../views/RunningView.vue';
import LogView from '../views/LogView.vue';
import ForbiddenView from '../views/ForbiddenView.vue';
import NotFoundView from '../views/NotFoundView.vue';

import BasisView from '../views/editor/BasisView.vue';
import VarsView from '../views/editor/VarsView.vue';
import ConnectionView from '../views/editor/ConnectionView.vue';
import DataView from '../views/editor/DataView.vue';
import HistoryView from '../views/editor/HistoryView.vue';
import AlarmView from '../views/editor/AlarmView.vue';
import ExternalDeviceView from '../views/editor/ExternalDeviceView.vue';
import AutomationView from '../views/editor/AutomationView.vue';
import LangView from '../views/editor/LangView.vue';
import UiDesignerView from '../views/editor/UiDesignerView.vue';
import SpcView from '../views/editor/SpcView.vue';
import FormulaView from '../views/editor/FormulaView.vue';

const routes = [
  { path: '/', name: 'Home', component: HomeView, meta: { title: '项目管理' } },
  { path: '/login', name: 'Login', component: LoginView, meta: { title: '用户登录' } },
  { path: '/403', name: 'Forbidden', component: ForbiddenView, meta: { title: '无权限' } },
  {
    path: '/editing/project/:projectId',
    name: 'ProjectEditing',
    component: ProjectEditorLayout,
    redirect: (to) => `/editing/project/${to.params.projectId}/basis`,
    children: [
      { path: 'basis', name: 'EditorBasis', component: BasisView, meta: { title: '基础配置' } },
      { path: 'vars', name: 'EditorVars', component: VarsView, meta: { title: '变量管理' } },
      { path: 'connection', name: 'EditorConnection', component: ConnectionView, meta: { title: '互联互通' } },
      { path: 'data', name: 'EditorData', component: DataView, meta: { title: '数据管理' } },
      { path: 'history', name: 'EditorHistory', component: HistoryView, meta: { title: '历史归档' } },
      { path: 'alarm', name: 'EditorAlarm', component: AlarmView, meta: { title: '报警管理' } },
      { path: 'externalDevice', name: 'EditorExternalDevice', component: ExternalDeviceView, meta: { title: '外设管理' } },
      { path: 'automation', name: 'EditorAutomation', component: AutomationView, meta: { title: '脚本与自动化' } },
      { path: 'lang', name: 'EditorLang', component: LangView, meta: { title: '多语言' } },
      { path: 'spc', name: 'EditorSpc', component: SpcView, meta: { title: 'SPC 统计分析' } },
      { path: 'formula', name: 'EditorFormula', component: FormulaView, meta: { title: '配方管理' } },
      { path: 'ui', name: 'EditorUi', component: UiDesignerView, meta: { title: 'UI 组态设计' } },
      { path: 'page/:pageId?', name: 'EditorPage', component: UiDesignerView, meta: { title: '页面设计' } },
    ],
  },
  {
    path: '/debugging/project/:projectId',
    name: 'ProjectDebugging',
    component: RunningView,
    meta: { title: '工程调试', mode: 'debug' },
  },
  {
    path: '/running/project/:projectId/page/:pageId?',
    name: 'ProjectRunning',
    component: RunningView,
    meta: { title: '工程运行', mode: 'run' },
  },
  {
    path: '/log/eventLog/project/:projectId',
    name: 'ProjectEventLog',
    component: LogView,
    meta: { title: '事件日志', logKind: 'event' },
  },
  {
    path: '/log/serverLog/project/:projectId',
    name: 'ProjectServerLog',
    component: LogView,
    meta: { title: '服务日志', logKind: 'server' },
  },
  { path: '/:notFound(.*)', name: 'NotFound', component: NotFoundView, meta: { title: '页面不存在' } },
];

const router = createRouter({
  history: createWebHashHistory(),
  routes,
});

router.afterEach((to) => {
  document.title = to.meta?.title ? `${to.meta.title} - CMS 2.37.8` : 'CMS 2.37.8';
});

export default router;
