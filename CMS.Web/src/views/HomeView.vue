<template>
  <div class="home-grid">
    <el-row :gutter="16">
      <el-col :span="17">
        <el-card class="dark-card">
          <template #header>
            <div class="card-header">
              <span>工程列表 (Project)</span>
              <div style="display: flex; gap: 8px;">
                <el-button size="small" type="primary" @click="showCreate = true">新建工程</el-button>
                <el-button size="small" @click="loadProjects">刷新</el-button>
              </div>
            </div>
          </template>

          <el-table :data="projects" v-loading="loading" stripe style="width: 100%;">
            <el-table-column prop="name" label="工程名称" min-width="180" />
            <el-table-column prop="id" label="ID" width="140" show-overflow-tooltip />
            <el-table-column label="运行状态" width="110">
              <template #default="{ row }">
                <el-tag :type="row.isRunning ? 'success' : 'info'" size="small">
                  {{ row.isRunning ? '运行中' : '已停止' }}
                </el-tag>
              </template>
            </el-table-column>
            <el-table-column label="操作" width="320" fixed="right">
              <template #default="{ row }">
                <el-button size="small" type="primary" @click="$router.push(`/editing/project/${row.id}/basis`)">编辑</el-button>
                <el-button size="small" type="success" @click="$router.push(`/running/project/${row.id}/page`)">运行态</el-button>
                <el-button size="small" @click="$router.push(`/debugging/project/${row.id}`)">调试</el-button>
                <el-button size="small" @click="$router.push(`/log/eventLog/project/${row.id}`)">日志</el-button>
              </template>
            </el-table-column>
          </el-table>
        </el-card>
      </el-col>

      <el-col :span="7">
        <el-card class="dark-card" style="margin-bottom: 16px;">
          <template #header>系统与服务状态</template>
          <div class="stat-item"><span>后端服务:</span><el-tag size="small" :type="serviceOnline ? 'success' : 'warning'">{{ serviceOnline ? '在线' : '未连接 (仅前端)' }}</el-tag></div>
          <div class="stat-item"><span>系统版本:</span><span>{{ aboutInfo?.version || '2.37.8 (25H2)' }}</span></div>
          <div class="stat-item"><span>已加载插件:</span><span>{{ plugins.length }} 个</span></div>
          <div v-if="storageInfo" class="stat-item"><span>存储占用:</span><span>{{ JSON.stringify(storageInfo).slice(0, 60) }}</span></div>
        </el-card>

        <el-card class="dark-card">
          <template #header>已安装业务插件</template>
          <el-empty v-if="!plugins.length" description="暂无插件数据（需连接 CMS.Host :18000）" :image-size="60" />
          <div v-else class="plugin-list">
            <el-tag v-for="p in plugins.slice(0, 20)" :key="p.id || p.name" size="small" style="margin: 3px;">
              {{ p.name || p.id }}
            </el-tag>
          </div>
        </el-card>
      </el-col>
    </el-row>

    <el-dialog v-model="showCreate" title="新建工程" width="420px">
      <el-form :model="newProject" label-width="80px">
        <el-form-item label="工程名称">
          <el-input v-model="newProject.name" placeholder="请输入工程名称" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="showCreate = false">取消</el-button>
        <el-button type="primary" @click="createProject">创建</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted } from 'vue';
import { ElMessage } from 'element-plus';
import { projectApi, systemApi } from '../api/cms';

const loading = ref(false);
const projects = ref([]);
const plugins = ref([]);
const aboutInfo = ref(null);
const storageInfo = ref(null);
const serviceOnline = ref(false);
const showCreate = ref(false);
const newProject = reactive({ name: '' });

async function loadProjects() {
  loading.value = true;
  try {
    const res = await projectApi.list();
    const raw = Array.isArray(res) ? res : (res?.data || res?.items || res?.children || []);
    const flat = [];
    const walk = (nodes) => {
      if (!Array.isArray(nodes)) return;
      for (const n of nodes) {
        if (n?.id != null) flat.push(n);
        if (Array.isArray(n?.children)) walk(n.children);
      }
    };
    walk(raw);
    projects.value = flat;
    serviceOnline.value = true;
  } catch {
    serviceOnline.value = false;
  } finally {
    loading.value = false;
  }
}

async function loadSystem() {
  try {
    const [about, pluginRes, storage] = await Promise.allSettled([
      systemApi.getAbout(),
      systemApi.getPlugins(),
      systemApi.getStorage(),
    ]);
    if (about.status === 'fulfilled') aboutInfo.value = about.value?.data ?? about.value;
    if (pluginRes.status === 'fulfilled') {
      const pv = pluginRes.value?.data ?? pluginRes.value;
      plugins.value = Array.isArray(pv) ? pv : [];
    }
    if (storage.status === 'fulfilled') storageInfo.value = storage.value?.data ?? storage.value;
  } catch {
    // ignore when backend offline
  }
}

async function createProject() {
  if (!newProject.name.trim()) {
    ElMessage.warning('请输入工程名称');
    return;
  }
  try {
    await projectApi.createNode({ name: newProject.name.trim() });
    ElMessage.success('创建成功');
    showCreate.value = false;
    newProject.name = '';
    loadProjects();
  } catch (err) {
    ElMessage.error(err.message || '创建失败');
  }
}

onMounted(() => {
  loadProjects();
  loadSystem();
});
</script>

<style scoped>
.dark-card {
  background: #1d1e1f;
  border-color: #363637;
  color: #e5eaf3;
}
.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}
.stat-item {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 6px 0;
  font-size: 13px;
  border-bottom: 1px solid #2b2d30;
}
.plugin-list {
  display: flex;
  flex-wrap: wrap;
}
</style>
