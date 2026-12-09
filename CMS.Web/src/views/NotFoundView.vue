<template>
  <el-result icon="info" title="404 页面不存在" sub-title="未找到匹配的路由">
    <template #extra>
      <el-button type="primary" @click="$router.push('/')">返回首页</el-button>
    </template>
  </el-result>
</template>
