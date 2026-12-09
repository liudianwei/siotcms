<template>
  <el-card class="dark-card">
    <template #header>外设管理 (相机 / 扫码枪 / 海康设备)</template>
    <el-table :data="peripherals" stripe>
      <el-table-column prop="name" label="设备名称" />
      <el-table-column prop="type" label="类型" width="140" />
      <el-table-column prop="status" label="状态" width="120" />
    </el-table>
    <el-empty v-if="!peripherals.length" description="暂无外设数据" />
  </el-card>
</template>

<script setup>
import { ref, onMounted } from 'vue';
import { viewApi } from '../../api/cms';

const props = defineProps({ projectId: String });
const peripherals = ref([]);

onMounted(async () => {
  try {
    const res = await viewApi.getPeripherals({ projectId: props.projectId });
    const d = res?.data ?? res;
    peripherals.value = Array.isArray(d) ? d : [];
  } catch {
    // ignore offline
  }
});
</script>

<style scoped>
.dark-card { background: #1d1e1f; border-color: #363637; color: #e5eaf3; }
</style>
