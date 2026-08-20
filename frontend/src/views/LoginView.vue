<template>
  <div class="login-wrap">
    <el-card class="login-card">
      <h2 class="title">港深 BIM AI 化系统</h2>
      <p class="subtitle">统一标准 · 自动派单 · 实时质检</p>
      <el-form @submit.prevent="onSubmit">
        <el-form-item>
          <el-input v-model="username" placeholder="用户名" size="large" />
        </el-form-item>
        <el-form-item>
          <el-input v-model="password" type="password" placeholder="密码" size="large" show-password />
        </el-form-item>
        <el-button type="primary" size="large" class="login-btn" :loading="loading" @click="onSubmit">
          登录
        </el-button>
      </el-form>
      <div class="tips">测试账号：admin / hk1 / sz1 / client　密码：Passw0rd!</div>
    </el-card>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import { useUserStore } from '../stores/user'

const username = ref('admin')
const password = ref('Passw0rd!')
const loading = ref(false)

const store = useUserStore()
const router = useRouter()
const route = useRoute()

async function onSubmit() {
  if (!username.value || !password.value) {
    ElMessage.warning('请输入用户名和密码')
    return
  }
  loading.value = true
  try {
    await store.login(username.value, password.value)
    const redirect = (route.query.redirect as string) || (store.role === 'ClientViewer' ? '/portal' : '/dashboard')
    router.push(redirect)
  } catch {
    // 错误提示已在 http 拦截器或 mock 中处理
  } finally {
    loading.value = false
  }
}
</script>

<style scoped>
.login-wrap {
  height: 100vh;
  display: flex;
  align-items: center;
  justify-content: center;
  background: linear-gradient(135deg, #1f3b73 0%, #2a5aa8 100%);
}
.login-card {
  width: 380px;
  padding: 12px 8px;
}
.title {
  text-align: center;
  margin: 0 0 4px;
}
.subtitle {
  text-align: center;
  color: #999;
  margin: 0 0 20px;
  font-size: 13px;
}
.login-btn {
  width: 100%;
}
.tips {
  margin-top: 14px;
  font-size: 12px;
  color: #bbb;
  text-align: center;
}
</style>
