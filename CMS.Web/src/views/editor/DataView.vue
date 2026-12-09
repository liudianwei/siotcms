<template>
  <el-row :gutter="16">
    <el-col :span="6">
      <el-card class="dark-card">
        <template #header>数据表配置树</template>
        <el-tree :data="tree" :props="{ label: 'name', children: 'children' }" @node-click="onSelectNode" />
      </el-card>
    </el-col>
    <el-col :span="18">
      <el-card class="dark-card">
        <template #header>
          <div class="row-between">
            <span>数据查询 (Data)</span>
            <el-button size="small" type="primary" @click="queryData">执行查询</el-button>
          </div>
        </template>
        <el-table :data="rows" v-loading="loading" stripe max-height="500">
          <el-table-column v-for="col in columns" :key="col" :prop="col" :label="col" min-width="140" />
        </el-table>
        <el-empty v-if="!rows.length && !loading" description="选择左侧数据表节点并执行查询" />
      </el-card>
    </el-col>
  </el-row>
</template>

<script setup>
import { ref, computed, onMounted } from 'vue';
import { dataApi } from '../../api/cms';

const props = defineProps({ projectId: String });
const tree = ref([]);
const rows = ref([]);
const selectedNode = ref(null);
const loading = ref(false);

const columns = computed(() => (rows.value.length ? Object.keys(rows.value[0]) : []));

async function loadTree() {
  try {
    const res = await dataApi.getConfigTree({ projectId: props.projectId });
    const d = res?.data ?? res;
    tree.value = Array.isArray(d) ? d : (d?.children || []);
  } catch {
    // ignore
  }
}

function onSelectNode(node) {
  selectedNode.value = node;
  queryData();
}

async function queryData() {
  if (!selectedNode.value?.id) return;
  loading.value = true;
  try {
    const res = await dataApi.queryData({ projectId: props.projectId, nodeId: selectedNode.value.id, pageSize: 50 });
    const d = res?.data ?? res;
    rows.value = Array.isArray(d) ? d : (d?.items || d?.records || []);
  } catch {
    rows.value = [];
  } finally {
    loading.value = false;
  }
}

onMounted(loadTree);
</script>

<style scoped>
.dark-card { background: #1d1e1f; border-color: #363637; color: #e5eaf3; }
.row-between { display: flex; justify-content: space-between; align-items: center; }
</style>
