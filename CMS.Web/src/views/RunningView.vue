<template>
  <el-card class="dark-card">
    <template #header>
      <div class="row-between">
        <span>{{ isDebug ? '工程调试态' : '工程运行态' }} - {{ projectId }}</span>
        <div style="display: flex; gap: 8px; align-items: center;">
          <el-tag size="small" :type="hubState === 'connected' ? 'success' : (polling ? 'warning' : 'info')">
            {{ hubState === 'connected' ? 'SignalR 实时推送' : (polling ? '轮询刷新中' : '已暂停') }}
          </el-tag>
          <el-button size="small" @click="polling = !polling">{{ polling ? '暂停轮询' : '开启轮询' }}</el-button>
          <el-button size="small" type="success" @click="startProject">启动工程</el-button>
          <el-button size="small" type="danger" @click="stopProject">停止工程</el-button>
          <el-button size="small" @click="loadState">刷新状态</el-button>
        </div>
      </div>
    </template>

    <el-row :gutter="16">
      <el-col :span="5">
        <div class="panel-title">页面导航树</div>
        <el-tree
          :data="pages"
          :props="{ label: 'name', children: 'children' }"
          highlight-current
          @node-click="selectPage"
        />
      </el-col>
      <el-col :span="19">
        <div class="status-bar">
          <span>当前页面: {{ activePageId || 'home' }}</span>
          <span>服务状态: {{ serviceStateText }}</span>
          <el-button link type="primary" size="small" @click="goDesign">前往 UI 设计器</el-button>
        </div>

        <div class="runtime-canvas">
          <template v-if="elements.length">
            <div
              v-for="el in elements"
              :key="el.id"
              class="runtime-item"
              :style="{
                left: el.x + 'px',
                top: el.y + 'px',
                width: el.w + 'px',
                height: el.h + 'px',
                background: el.bgColor,
                color: el.textColor,
              }"
              @click="onElementClick(el)"
            >
              <span v-if="el.type === 'indicator'" class="dot" :class="{ on: Boolean(liveValues[el.bindingVar] ?? el.active) }" />
              <span>{{ el.type === 'value' && el.bindingVar ? (liveValues[el.bindingVar] ?? el.text) : el.text }}</span>
            </div>
          </template>
          <el-empty v-else description="当前页面暂无组态控件，可在 UI 组态设计器中添加并保存页面节点" />
        </div>
      </el-col>
    </el-row>
  </el-card>
</template>

<script setup>
import { ref, computed, watch, onMounted, onBeforeUnmount } from 'vue';
import { useRoute, useRouter } from 'vue-router';
import { ElMessage } from 'element-plus';
import { projectApi, viewApi, variableApi } from '../api/cms';
import { createVariablesHubConnection } from '../api/signalr';

const route = useRoute();
const router = useRouter();
const projectId = computed(() => String(route.params.projectId || ''));
const activePageId = computed(() => String(route.params.pageId || ''));
const isDebug = computed(() => route.meta?.mode === 'debug');

const pages = ref([]);
const elements = ref([]);
const liveValues = ref({});
const serviceState = ref(null);
const polling = ref(true);
const hubState = ref('disconnected');
let timer = null;
let hubClient = null;

const serviceStateText = computed(() => {
  if (!serviceState.value) return '未连接/离线';
  return typeof serviceState.value === 'string' ? serviceState.value : JSON.stringify(serviceState.value);
});

async function loadPageElements() {
  try {
    const res = await viewApi.getNode({
      projectId: projectId.value,
      nodeId: activePageId.value || 'home',
    });
    const d = res?.data ?? res;
    elements.value = Array.isArray(d?.elements) ? d.elements : [];
  } catch {
    elements.value = [];
  }
}

async function refreshVariables() {
  const vars = elements.value.map((x) => x.bindingVar).filter(Boolean);
  if (!vars.length) return;
  try {
    const res = await variableApi.getValuesRaw({ projectId: projectId.value, names: vars });
    const d = res?.data ?? res;
    if (d && typeof d === 'object') {
      liveValues.value = { ...liveValues.value, ...d };
    }
  } catch {
    // ignore offline
  }
}

async function loadState() {
  try {
    const [treeRes, svcRes] = await Promise.allSettled([
      viewApi.getTree({ projectId: projectId.value }),
      projectApi.getServiceState({ projectId: projectId.value }),
    ]);
    if (treeRes.status === 'fulfilled') {
      const d = treeRes.value?.data ?? treeRes.value;
      pages.value = Array.isArray(d) ? d : (d?.children || []);
    }
    if (svcRes.status === 'fulfilled') {
      serviceState.value = svcRes.value?.data ?? svcRes.value;
    }
    await loadPageElements();
    await refreshVariables();
  } catch {
    // ignore
  }
}

function selectPage(node) {
  if (node?.id) {
    const base = isDebug.value ? 'debugging' : 'running';
    router.push(`/${base}/project/${projectId.value}/page/${node.id}`);
  }
}

function goDesign() {
  router.push(`/editing/project/${projectId.value}/ui`);
}

async function onElementClick(el) {
  if (el.type !== 'button' || !el.bindingVar) return;
  try {
    const nextVal = !(liveValues.value[el.bindingVar] ?? false);
    await variableApi.setValues({
      projectId: projectId.value,
      values: { [el.bindingVar]: nextVal },
    });
    liveValues.value[el.bindingVar] = nextVal;
    ElMessage.success(`已写入 ${el.bindingVar} = ${nextVal}`);
  } catch (err) {
    ElMessage.error(err.message || '写入失败');
  }
}

async function startProject() {
  try {
    await projectApi.startService({ projectId: projectId.value });
    ElMessage.success('已发送启动指令');
    loadState();
  } catch (err) {
    ElMessage.error(err.message);
  }
}

async function stopProject() {
  try {
    await projectApi.stopService({ projectId: projectId.value });
    ElMessage.success('已发送停止指令');
    loadState();
  } catch (err) {
    ElMessage.error(err.message);
  }
}

watch(activePageId, loadPageElements);

onMounted(async () => {
  loadState();
  hubClient = createVariablesHubConnection({
    onVariablesChange(payload) {
      const next = { ...liveValues.value };
      for (const [k, item] of Object.entries(payload)) {
        next[k] = item && typeof item === 'object' && 'value' in item ? item.value : item;
      }
      liveValues.value = next;
    },
    onStateChange(state) {
      hubState.value = state;
    },
  });
  try {
    await hubClient.start();
  } catch {
    hubState.value = 'disconnected';
  }
  timer = setInterval(() => {
    if (polling.value && hubState.value !== 'connected') {
      refreshVariables();
    }
  }, 2000);
});

onBeforeUnmount(() => {
  if (timer) clearInterval(timer);
  hubClient?.stop().catch(() => {});
});
</script>

<style scoped>
.dark-card { background: #1d1e1f; border-color: #363637; color: #e5eaf3; }
.row-between { display: flex; justify-content: space-between; align-items: center; }
.panel-title { font-size: 13px; font-weight: 600; margin-bottom: 8px; }
.status-bar {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 10px;
  font-size: 12px;
  color: #909399;
}
.runtime-canvas {
  position: relative;
  min-height: 500px;
  border: 1px dashed #3a3d42;
  border-radius: 6px;
  padding: 16px;
  background: #141414;
  overflow: hidden;
}
.runtime-item {
  position: absolute;
  border: 1px solid #4c4d4f;
  border-radius: 4px;
  padding: 4px 8px;
  display: flex;
  align-items: center;
  gap: 6px;
  font-size: 13px;
  box-sizing: border-box;
  cursor: pointer;
}
.dot {
  width: 10px;
  height: 10px;
  border-radius: 50%;
  background: #909399;
}
.dot.on {
  background: #67c23a;
}
</style>
