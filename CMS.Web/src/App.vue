<template>
  <el-container class="cms-root">
    <el-header class="cms-header" height="52px">
      <div class="cms-brand" @click="$router.push('/')">
        <span class="cms-logo">CMS 2.37.8</span>
        <el-tag size="small" type="info" effect="dark">25H2</el-tag>
      </div>

      <div class="cms-nav-actions">
        <el-button text @click="$router.push('/')">项目管理</el-button>
        <el-button v-if="currentUser" text @click="handleLogout">
          {{ currentUser.userName || currentUser.name || '已登录' }} (退出)
        </el-button>
        <el-button v-else type="primary" size="small" @click="$router.push('/login')">登录</el-button>
      </div>
    </el-header>

    <el-main class="cms-main">
      <router-view />
    </el-main>
  </el-container>
</template>

<script setup>
import { ref, onMounted } from 'vue';
import { useRouter } from 'vue-router';
import { authApi } from './api/cms';
import { getToken, setToken } from './api/client';

const router = useRouter();
const currentUser = ref(null);

async function loadUser() {
  if (!getToken()) return;
  try {
    const res = await authApi.getCurrentUser();
    currentUser.value = res?.data ?? res ?? null;
  } catch {
    currentUser.value = null;
  }
}

async function handleLogout() {
  try {
    await authApi.logout();
  } catch {
    // ignore
  }
  setToken('');
  currentUser.value = null;
  router.push('/login');
}

onMounted(loadUser);
</script>

<style>
html, body, #app {
  margin: 0;
  padding: 0;
  height: 100%;
  background: #141414;
  color: #e5eaf3;
  font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, 'PingFang SC', 'Microsoft YaHei', sans-serif;
}
.cms-root {
  min-height: 100vh;
}
.cms-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  background: #1a1b1d;
  border-bottom: 1px solid #2e3033;
  padding: 0 20px;
}
.cms-brand {
  display: flex;
  align-items: center;
  gap: 8px;
  cursor: pointer;
}
.cms-logo {
  font-weight: 600;
  font-size: 16px;
  letter-spacing: 0.3px;
}
.cms-nav-actions {
  display: flex;
  align-items: center;
  gap: 10px;
}
.cms-main {
  padding: 16px;
}
</style>
