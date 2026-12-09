<template>
  <el-card class="dark-card">
    <template #header>
      <div class="row-between">
        <span>基础配置与全局参数 (Basis)</span>
        <el-button size="small" @click="loadData">刷新</el-button>
      </div>
    </template>
    <el-descriptions :column="2" border>
      <el-descriptions-item label="工程 ID">{{ projectId }}</el-descriptions-item>
      <el-descriptions-item label="节点信息">{{ nodeInfo?.name || '-' }}</el-descriptions-item>
    </el-descriptions>
    <h4 style="margin: 16px 0 8px;">全局参数</h4>
    <el-table :data="globalParams" stripe max-height="420">
      <el-table-column prop="name" label="参数名" width="220" />
      <el-table-column prop="value" label="参数值" />
      <el-table-column prop="description" label="说明" />
    </el-table>
  </el-card>
</template>

<script setup>
import { ref, onMounted } from 'vue';
import { projectApi } from '../../api/cms';

const props = defineProps({ projectId: String });
const nodeInfo = ref(null);
const globalParams = ref([]);

async function loadData() {
  const [nRes, gRes] = await Promise.allSettled([
    projectApi.getNode({ projectId: props.projectId }),
    projectApi.getGlobalParams({ projectId: props.projectId }),
  ]);
  if (nRes.status === 'fulfilled') nodeInfo.value = nRes.value?.data ?? nRes.value;
  if (gRes.status === 'fulfilled') {
    const d = gRes.value?.data ?? gRes.value;
    globalParams.value = Array.isArray(d) ? d : [];
  }
}

onMounted(loadData);
</script>

<style scoped>
.dark-card { background: #1d1e1f; border-color: #363637; color: #e5eaf3; }
.row-between { display: flex; justify-content: space-between; align-items: center; }
</style>
