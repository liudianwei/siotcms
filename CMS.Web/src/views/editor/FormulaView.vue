<template>
  <el-row :gutter="16">
    <el-col :span="8">
      <el-card class="dark-card">
        <template #header>
          <div class="header-row">
            <span>配方集 (Formula Sets)</span>
            <el-button type="primary" size="small" @click="loadSets">刷新</el-button>
          </div>
        </template>
        <el-table :data="formulaSets" size="small" highlight-current-row @current-change="selectSet">
          <el-table-column prop="name" label="名称" />
          <el-table-column prop="description" label="说明" />
        </el-table>
      </el-card>
    </el-col>
    <el-col :span="16">
      <el-card class="dark-card">
        <template #header>
          <div class="header-row">
            <span>配方项与参数 ({{ currentSet?.name || '未选择' }})</span>
            <el-button type="success" size="small" :disabled="!currentSet" @click="saveFormula">保存配方</el-button>
          </div>
        </template>
        <el-table :data="ingredients" size="small">
          <el-table-column prop="variableName" label="关联变量" width="200" />
          <el-table-column label="设定值" width="180">
            <template #default="{ row }">
              <el-input v-model="row.value" size="small" />
            </template>
          </el-table-column>
          <el-table-column prop="unit" label="单位" width="100" />
          <el-table-column prop="remark" label="备注" />
        </el-table>
      </el-card>
    </el-col>
  </el-row>
</template>

<script setup>
import { ref, onMounted } from 'vue';
import { ElMessage } from 'element-plus';
import { formulaApi } from '../../api/cms';

const props = defineProps({ projectId: String });
const formulaSets = ref([]);
const currentSet = ref(null);
const ingredients = ref([]);

async function loadSets() {
  try {
    const res = await formulaApi.getAllSets({ projectId: props.projectId });
    const d = res?.data ?? res;
    formulaSets.value = Array.isArray(d) ? d : (d?.items || []);
  } catch {
    formulaSets.value = [];
  }
}

function selectSet(row) {
  currentSet.value = row;
  ingredients.value = Array.isArray(row?.ingredients) ? row.ingredients : [];
}

async function saveFormula() {
  if (!currentSet.value) return;
  try {
    await formulaApi.saveFormula({
      projectId: props.projectId,
      formulaSetId: currentSet.value.id,
      ingredients: ingredients.value,
    });
    ElMessage.success('配方已保存');
  } catch (err) {
    ElMessage.error(err.message || '保存失败');
  }
}

onMounted(loadSets);
</script>

<style scoped>
.dark-card { background: #1d1e1f; border-color: #363637; color: #e5eaf3; }
.header-row { display: flex; justify-content: space-between; align-items: center; }
</style>
