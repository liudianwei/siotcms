<template>
  <div class="login-wrap">
    <el-card class="login-card">
      <template #header>
        <div style="font-size: 16px; font-weight: 600;">CMS 2.37.8 系统登录</div>
      </template>
      <el-form :model="form" label-position="top" @submit.prevent="submitLogin">
        <el-form-item label="用户名">
          <el-input v-model="form.userName" placeholder="请输入用户名" autocomplete="username" />
        </el-form-item>
        <el-form-item label="密码">
          <el-input v-model="form.password" type="password" show-password placeholder="请输入密码" autocomplete="current-password" />
        </el-form-item>
        <el-button type="primary" native-type="submit" :loading="loading" style="width: 100%; margin-top: 8px;">
          登录
        </el-button>
      </el-form>
    </el-card>
  </div>
</template>

<script setup>
import { reactive, ref } from 'vue';
import { useRouter } from 'vue-router';
import { ElMessage } from 'element-plus';
import { authApi } from '../api/cms';
import { setToken } from '../api/client';

const router = useRouter();
const loading = ref(false);
const form = reactive({ userName: '', password: '' });

async function submitLogin() {
  if (!form.userName || !form.password) {
    ElMessage.warning('请输入用户名和密码');
    return;
  }
  loading.value = true;
  try {
    const res = await authApi.login({ userName: form.userName, password: form.password });
    const token = res?.token || res?.data?.token || res?.accessToken || '';
    if (token) {
      setToken(token);
    }
    ElMessage.success('登录成功');
    router.push('/');
  } catch (err) {
    ElMessage.error(err.message || '登录失败');
  } finally {
    loading.value = false;
  }
}
</script>

<style scoped>
.login-wrap {
  display: flex;
  justify-content: center;
  align-items: center;
  min-height: calc(100vh - 100px);
}
.login-card {
  width: 380px;
  background: #1d1e1f;
  border-color: #363637;
  color: #e5eaf3;
}
</style>
