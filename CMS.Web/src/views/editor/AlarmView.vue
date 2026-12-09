<template>
  <el-card class="dark-card">
    <template #header>
      <div class="row-between">
        <span>报警管理 (Alarm)</span>
        <div style="display: flex; gap: 8px; align-items: center;">
          <el-tag size="small" :type="alarmTriggered ? 'danger' : (hubState === 'connected' ? 'success' : 'info')">
            {{ alarmTriggered ? '检测到报警触发' : (hubState === 'connected' ? 'SignalR 实时监听' : '离线') }}
          </el-tag>
          <el-button size="small" type="primary" @click="addDialog.visible = true">新增点位</el-button>
          <el-button size="small" @click="loadCurrent">刷新</el-button>
        </div>
      </div>
    </template>

    <el-tabs v-model="tab" @tab-change="loadCurrent">
      <el-tab-pane label="报警点位" name="points">
        <el-row :gutter="12">
          <el-col :span="6">
            <el-tree :data="folders" :props="{ label: 'name', children: 'children' }" @node-click="onSelectFolder" />
          </el-col>
          <el-col :span="18">
            <el-table :data="points" v-loading="loading" stripe max-height="480">
              <el-table-column prop="name" label="报警名称" min-width="160" />
              <el-table-column prop="variableName" label="关联变量" width="160" />
              <el-table-column prop="levelName" label="报警等级" width="120" />
              <el-table-column prop="description" label="描述" min-width="200" show-overflow-tooltip />
              <el-table-column label="操作" width="90">
                <template #default="{ row }">
                  <el-button link type="danger" size="small" @click="removePoint(row)">删除</el-button>
                </template>
              </el-table-column>
            </el-table>
          </el-col>
        </el-row>
      </el-tab-pane>
      <el-tab-pane label="报警等级" name="levels">
        <el-table :data="levels" stripe>
          <el-table-column prop="name" label="等级名称" />
          <el-table-column prop="priority" label="优先级" width="100" />
          <el-table-column prop="color" label="颜色" width="120" />
        </el-table>
      </el-tab-pane>
      <el-tab-pane label="报警类型" name="types">
        <el-table :data="typeGroups" stripe>
          <el-table-column prop="name" label="类型组" />
          <el-table-column prop="code" label="编码" width="160" />
        </el-table>
      </el-tab-pane>
      <el-tab-pane label="记录配置" name="record">
        <pre class="json-pre">{{ JSON.stringify(recordConfig, null, 2) }}</pre>
      </el-tab-pane>
    </el-tabs>

    <el-dialog v-model="addDialog.visible" title="新增报警点位" width="420px">
      <el-form label-width="88px">
        <el-form-item label="报警名称">
          <el-input v-model="addDialog.name" />
        </el-form-item>
        <el-form-item label="关联变量">
          <el-input v-model="addDialog.variableName" />
        </el-form-item>
        <el-form-item label="描述">
          <el-input v-model="addDialog.description" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="addDialog.visible = false">取消</el-button>
        <el-button type="primary" @click="submitAddPoint">确定</el-button>
      </template>
    </el-dialog>
  </el-card>
</template>

<script setup>
import { ref, reactive, onMounted, onBeforeUnmount } from 'vue';
import { ElMessage } from 'element-plus';
import { alarmApi } from '../../api/cms';
import { createDataEventHubConnection } from '../../api/signalr';

const props = defineProps({ projectId: String });
const tab = ref('points');
const loading = ref(false);
const folders = ref([]);
const points = ref([]);
const levels = ref([]);
const typeGroups = ref([]);
const recordConfig = ref({});
const folderId = ref('');
const hubState = ref('disconnected');
const alarmTriggered = ref(false);
const addDialog = reactive({ visible: false, name: '', variableName: '', description: '' });
const ALARM_CALLBACK_ID = 'alarm_view_monitor';
let dataEventHub = null;

async function syncAlarmSubscription() {
  if (!dataEventHub || hubState.value !== 'connected') return;
  const ids = points.value.map((p) => p?.id).filter(Boolean);
  if (!ids.length) return;
  try {
    await dataEventHub.subscribeAlarms({
      alarmPointIDs: ids,
      state: 1,
      all: false,
      callbackId: ALARM_CALLBACK_ID,
      onEvent(ev) {
        alarmTriggered.value = Boolean(ev?.isAny || ev?.isAll || ev?.triggerState === 1);
      },
    });
  } catch {
    // ignore offline/hub error
  }
}

async function loadCurrent() {
  loading.value = true;
  try {
    if (tab.value === 'points') {
      const [fRes, pRes] = await Promise.allSettled([
        alarmApi.getFolderTree({ projectId: props.projectId }),
        alarmApi.queryPoints({ projectId: props.projectId, folderId: folderId.value || undefined }),
      ]);
      if (fRes.status === 'fulfilled') {
        const d = fRes.value?.data ?? fRes.value;
        folders.value = Array.isArray(d) ? d : (d?.children || []);
      }
      if (pRes.status === 'fulfilled') {
        const d = pRes.value?.data ?? pRes.value;
        points.value = Array.isArray(d) ? d : (d?.items || []);
        syncAlarmSubscription();
      }
    } else if (tab.value === 'levels') {
      const r = await alarmApi.queryLevels({ projectId: props.projectId });
      levels.value = r?.data ?? r ?? [];
    } else if (tab.value === 'types') {
      const r = await alarmApi.queryTypeGroups({ projectId: props.projectId });
      typeGroups.value = r?.data ?? r ?? [];
    } else if (tab.value === 'record') {
      const r = await alarmApi.queryRecordConfig({ projectId: props.projectId });
      recordConfig.value = r?.data ?? r ?? {};
    }
  } catch {
    // ignore offline
  } finally {
    loading.value = false;
  }
}

function onSelectFolder(node) {
  folderId.value = node?.id || '';
  loadCurrent();
}

async function submitAddPoint() {
  if (!addDialog.name) return;
  try {
    await alarmApi.addPoint({
      projectId: props.projectId,
      folderId: folderId.value || undefined,
      name: addDialog.name,
      variableName: addDialog.variableName,
      description: addDialog.description,
    });
    ElMessage.success('已新增报警点位');
    addDialog.visible = false;
    addDialog.name = '';
    addDialog.variableName = '';
    addDialog.description = '';
    loadCurrent();
  } catch (err) {
    ElMessage.error(err.message);
  }
}

async function removePoint(row) {
  if (!row?.id) return;
  try {
    await alarmApi.deletePoints({ projectId: props.projectId, ids: [row.id] });
    ElMessage.success('已删除');
    loadCurrent();
  } catch (err) {
    ElMessage.error(err.message);
  }
}

onMounted(async () => {
  loadCurrent();
  dataEventHub = createDataEventHubConnection({
    onStateChange(state) {
      hubState.value = state;
      if (state === 'connected') syncAlarmSubscription();
    },
  });
  try {
    await dataEventHub.start();
    await syncAlarmSubscription();
  } catch {
    hubState.value = 'disconnected';
  }
});

onBeforeUnmount(() => {
  dataEventHub?.unsubscribeAlarms(ALARM_CALLBACK_ID);
  dataEventHub?.stop().catch(() => {});
});
</script>

<style scoped>
.dark-card { background: #1d1e1f; border-color: #363637; color: #e5eaf3; }
.row-between { display: flex; justify-content: space-between; align-items: center; }
.json-pre { background: #141414; padding: 12px; border-radius: 6px; overflow: auto; max-height: 440px; }
</style>
