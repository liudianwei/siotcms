<template>
  <el-row :gutter="16">
    <el-col :span="6">
      <el-card class="dark-card">
        <template #header>通道树 (Tunnel)</template>
        <el-tree :data="tunnels" :props="{ label: 'name', children: 'children' }" @node-click="onSelectTunnel" />
      </el-card>
    </el-col>
    <el-col :span="18">
      <el-card class="dark-card">
        <template #header>
          <div class="row-between">
            <span>变量列表 (Variables)</span>
            <div style="display: flex; gap: 8px;">
              <el-input v-model="keyword" size="small" placeholder="搜索变量名" style="width: 200px;" clearable @keyup.enter="loadVariables" />
              <el-button size="small" type="primary" @click="loadVariables">查询</el-button>
              <el-button size="small" @click="refreshLiveValues">读取实时值</el-button>
            </div>
          </div>
        </template>

        <el-table :data="variables" v-loading="loading" stripe max-height="540">
          <el-table-column prop="name" label="变量名称" min-width="180" />
          <el-table-column prop="dataType" label="数据类型" width="110" />
          <el-table-column prop="address" label="寄存器/地址" width="160" />
          <el-table-column prop="value" label="当前值" width="140" />
          <el-table-column label="操作" width="120">
            <template #default="{ row }">
              <el-button size="small" link type="primary" @click="openWrite(row)">写值</el-button>
            </template>
          </el-table-column>
        </el-table>
      </el-card>
    </el-col>

    <el-dialog v-model="writeDialog.visible" title="写入变量值" width="380px">
      <el-form label-width="80px">
        <el-form-item label="变量名">{{ writeDialog.row?.name }}</el-form-item>
        <el-form-item label="目标值">
          <el-input v-model="writeDialog.value" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="writeDialog.visible = false">取消</el-button>
        <el-button type="primary" @click="submitWrite">写入</el-button>
      </template>
    </el-dialog>
  </el-row>
</template>

<script setup>
import { ref, reactive, onMounted } from 'vue';
import { ElMessage } from 'element-plus';
import { variableApi } from '../../api/cms';

const props = defineProps({ projectId: String });
const tunnels = ref([]);
const variables = ref([]);
const selectedTunnelId = ref('');
const keyword = ref('');
const loading = ref(false);
const writeDialog = reactive({ visible: false, row: null, value: '' });

async function loadTunnels() {
  try {
    const res = await variableApi.getTunnelTree({ projectId: props.projectId });
    const d = res?.data ?? res;
    tunnels.value = Array.isArray(d) ? d : (d?.children || []);
  } catch {
    // ignore
  }
}

async function loadVariables() {
  loading.value = true;
  try {
    const res = await variableApi.query({
      projectId: props.projectId,
      tunnelId: selectedTunnelId.value || undefined,
      keyword: keyword.value || undefined,
      pageIndex: 1,
      pageSize: 100,
    });
    const d = res?.data ?? res;
    variables.value = Array.isArray(d) ? d : (d?.items || d?.records || []);
  } catch {
    variables.value = [];
  } finally {
    loading.value = false;
  }
}

function onSelectTunnel(node) {
  selectedTunnelId.value = node?.id || '';
  loadVariables();
}

async function refreshLiveValues() {
  if (!variables.value.length) return;
  try {
    const names = variables.value.map((v) => v.name).filter(Boolean);
    const res = await variableApi.getValuesRaw({ projectId: props.projectId, names });
    const map = res?.data ?? res ?? {};
    variables.value = variables.value.map((v) => ({ ...v, value: map[v.name] ?? v.value }));
  } catch (err) {
    ElMessage.error(err.message);
  }
}

function openWrite(row) {
  writeDialog.row = row;
  writeDialog.value = String(row.value ?? '');
  writeDialog.visible = true;
}

async function submitWrite() {
  try {
    await variableApi.setValues({
      projectId: props.projectId,
      values: { [writeDialog.row.name]: writeDialog.value },
    });
    ElMessage.success('写值成功');
    writeDialog.visible = false;
    refreshLiveValues();
  } catch (err) {
    ElMessage.error(err.message);
  }
}

onMounted(() => {
  loadTunnels();
  loadVariables();
});
</script>

<style scoped>
.dark-card { background: #1d1e1f; border-color: #363637; color: #e5eaf3; }
.row-between { display: flex; justify-content: space-between; align-items: center; }
</style>
