<template>
  <el-card class="dark-card">
    <template #header>
      <div class="row-between">
        <span>系统与工程日志 ({{ projectId }})</span>
        <el-button size="small" @click="loadLogs">刷新</el-button>
      </div>
    </template>

    <el-tabs v-model="activeTab" @tab-change="loadLogs">
      <el-tab-pane label="模块日志" name="module" />
      <el-tab-pane label="登录日志" name="login" />
      <el-tab-pane label="设备日志" name="device" />
      <el-tab-pane label="服务端日志选项" name="server" />
    </el-tabs>

    <el-table :data="rows" v-loading="loading" stripe max-height="520">
      <el-table-column prop="time" label="时间" width="180" />
      <el-table-column prop="level" label="级别" width="100" />
      <el-table-column prop="module" label="模块/来源" width="180" />
      <el-table-column prop="message" label="内容" min-width="320" show-overflow-tooltip />
    </el-table>
  </el-card>
</template>

<script setup>
import { ref, computed, onMounted } from 'vue';
import { useRoute } from 'vue-router';
import { logApi } from '../api/cms';

const route = useRoute();
const projectId = computed(() => String(route.params.projectId || ''));
const activeTab = ref(route.meta?.logKind === 'server' ? 'server' : 'module');
const loading = ref(false);
const rows = ref([]);

async function loadLogs() {
  loading.value = true;
  rows.value = [];
  try {
    let res;
    if (activeTab.value === 'login') res = await logApi.getLoginLogs({ projectId: projectId.value });
    else if (activeTab.value === 'device') res = await logApi.getDeviceLogs({ projectId: projectId.value });
    else if (activeTab.value === 'server') res = await logApi.getServerLogOptions();
    else res = await logApi.getModuleLogs({ projectId: projectId.value });
    const d = res?.data ?? res;
    rows.value = Array.isArray(d) ? d : (d?.items || []);
  } catch {
    // ignore offline
  } finally {
    loading.value = false;
  }
}

onMounted(loadLogs);
</script>

<style scoped>
.dark-card { background: #1d1e1f; border-color: #363637; color: #e5eaf3; }
.row-between { display: flex; justify-content: space-between; align-items: center; }
</style>
