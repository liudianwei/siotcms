<template>
  <el-container class="editor-shell">
    <el-aside width="200px" class="editor-aside">
      <div class="project-badge">
        <div class="label">当前工程</div>
        <div class="pid" :title="projectId">{{ projectId }}</div>
      </div>

      <el-menu
        :default-active="activeMenu"
        router
        background-color="#1a1b1d"
        text-color="#cfd3dc"
        active-text-color="#409eff"
      >
        <el-menu-item :index="`${base}/basis`">基础配置</el-menu-item>
        <el-menu-item :index="`${base}/vars`">变量管理</el-menu-item>
        <el-menu-item :index="`${base}/connection`">互联互通</el-menu-item>
        <el-menu-item :index="`${base}/data`">数据管理</el-menu-item>
        <el-menu-item :index="`${base}/history`">历史归档</el-menu-item>
        <el-menu-item :index="`${base}/alarm`">报警管理</el-menu-item>
        <el-menu-item :index="`${base}/externalDevice`">外设管理</el-menu-item>
        <el-menu-item :index="`${base}/automation`">脚本与自动化</el-menu-item>
        <el-menu-item :index="`${base}/lang`">多语言</el-menu-item>
        <el-menu-item :index="`${base}/spc`">SPC 统计分析</el-menu-item>
        <el-menu-item :index="`${base}/formula`">配方管理</el-menu-item>
        <el-menu-item :index="`${base}/ui`">UI 组态设计</el-menu-item>
      </el-menu>
    </el-aside>

    <el-main class="editor-content">
      <router-view :project-id="projectId" />
    </el-main>
  </el-container>
</template>

<script setup>
import { computed } from 'vue';
import { useRoute } from 'vue-router';

const route = useRoute();
const projectId = computed(() => String(route.params.projectId || ''));
const base = computed(() => `/editing/project/${projectId.value}`);
const activeMenu = computed(() => route.path);
</script>

<style scoped>
.editor-shell {
  min-height: calc(100vh - 84px);
  border: 1px solid #2e3033;
  border-radius: 6px;
  overflow: hidden;
}
.editor-aside {
  background: #1a1b1d;
  border-right: 1px solid #2e3033;
}
.project-badge {
  padding: 12px 16px;
  border-bottom: 1px solid #2e3033;
}
.project-badge .label {
  font-size: 11px;
  color: #909399;
}
.project-badge .pid {
  font-size: 13px;
  font-weight: 600;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}
.editor-content {
  background: #141414;
  padding: 16px;
}
</style>
