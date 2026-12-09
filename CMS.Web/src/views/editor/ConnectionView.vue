<template>
  <el-row :gutter="16">
    <el-col :span="12">
      <el-card class="dark-card">
        <template #header>外部连接树 (/api/v1/connection/tree)</template>
        <el-tree :data="mainTree" :props="{ label: 'name', children: 'children' }" />
      </el-card>
    </el-col>
    <el-col :span="12">
      <el-card class="dark-card">
        <template #header>数据库互联树 (/api/v1/interconnection/dbconnectionitem/tree)</template>
        <el-tree :data="dbTree" :props="{ label: 'name', children: 'children' }" />
      </el-card>
    </el-col>
  </el-row>
</template>

<script setup>
import { ref, onMounted } from 'vue';
import { dataApi } from '../../api/cms';

const props = defineProps({ projectId: String });
const mainTree = ref([]);
const dbTree = ref([]);

onMounted(async () => {
  const [mRes, dRes] = await Promise.allSettled([
    dataApi.getMainConnectionTree({ projectId: props.projectId }),
    dataApi.getConnectionTree({ projectId: props.projectId }),
  ]);
  if (mRes.status === 'fulfilled') {
    const d = mRes.value?.data ?? mRes.value;
    mainTree.value = Array.isArray(d) ? d : (d?.children || []);
  }
  if (dRes.status === 'fulfilled') {
    const d = dRes.value?.data ?? dRes.value;
    dbTree.value = Array.isArray(d) ? d : (d?.children || []);
  }
});
</script>

<style scoped>
.dark-card { background: #1d1e1f; border-color: #363637; color: #e5eaf3; }
</style>
