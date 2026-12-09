<template>
  <el-row :gutter="16">
    <el-col :span="8">
      <el-card class="dark-card">
        <template #header>历史归档树 (HistoricArchive)</template>
        <el-tree :data="archiveTree" :props="{ label: 'name', children: 'children' }" />
      </el-card>
    </el-col>
    <el-col :span="16">
      <el-card class="dark-card">
        <template #header>趋势曲线组 (Trend CurveGroup)</template>
        <el-table :data="curveGroups" stripe>
          <el-table-column prop="name" label="曲线组名称" />
          <el-table-column prop="id" label="ID" width="180" />
        </el-table>
      </el-card>
    </el-col>
  </el-row>
</template>

<script setup>
import { ref, onMounted } from 'vue';
import { dataApi } from '../../api/cms';

const props = defineProps({ projectId: String });
const archiveTree = ref([]);
const curveGroups = ref([]);

onMounted(async () => {
  const [hRes, cRes] = await Promise.allSettled([
    dataApi.getHistoryTree({ projectId: props.projectId }),
    dataApi.getCurveGroups({ projectId: props.projectId }),
  ]);
  if (hRes.status === 'fulfilled') {
    const d = hRes.value?.data ?? hRes.value;
    archiveTree.value = Array.isArray(d) ? d : (d?.children || []);
  }
  if (cRes.status === 'fulfilled') {
    const d = cRes.value?.data ?? cRes.value;
    curveGroups.value = Array.isArray(d) ? d : [];
  }
});
</script>

<style scoped>
.dark-card { background: #1d1e1f; border-color: #363637; color: #e5eaf3; }
</style>
