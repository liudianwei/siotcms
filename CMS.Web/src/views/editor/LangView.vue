<template>
  <el-card class="dark-card">
    <template #header>多语言配置 (MultipleLanguage)</template>
    <el-table :data="langs" stripe>
      <el-table-column prop="languageType" label="语言代码" width="160" />
      <el-table-column prop="name" label="语言名称" />
      <el-table-column prop="isDefault" label="默认" width="100" />
    </el-table>
    <el-empty v-if="!langs.length" description="暂无多语言列表" />
  </el-card>
</template>

<script setup>
import { ref, onMounted } from 'vue';
import { viewApi } from '../../api/cms';

const props = defineProps({ projectId: String });
const langs = ref([]);

onMounted(async () => {
  try {
    const res = await viewApi.getLanguages({ projectId: props.projectId });
    const d = res?.data ?? res;
    langs.value = Array.isArray(d) ? d : [];
  } catch {
    // ignore offline
  }
});
</script>

<style scoped>
.dark-card { background: #1d1e1f; border-color: #363637; color: #e5eaf3; }
</style>
