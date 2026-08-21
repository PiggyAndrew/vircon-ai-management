<template>
  <div class="login-wrap">
    <div class="login-card">
      <div class="brand-head">
        <div class="brand-logo">港深</div>
        <div class="brand-title">港深 BIM AI 化系统</div>
        <div class="brand-sub">通用项目管理 · 工作包协作 · 智能适配</div>
      </div>
      <el-form @submit.prevent="onSubmit">
        <el-form-item>
          <el-input v-model="username" placeholder="用户名" size="large">
            <template #prefix><el-icon><User /></el-icon></template>
          </el-input>
        </el-form-item>
        <el-form-item>
          <el-input v-model="password" type="password" placeholder="密码" size="large" show-password>
            <template #prefix><el-icon><Lock /></el-icon></template>
          </el-input>
        </el-form-item>
        <el-button type="primary" size="large" class="login-btn" :loading="loading" @click="onSubmit">
          登录
        </el-button>
      </el-form>
      <div class="tips">
        <div>测试账号：admin / hk1 / sz1 / client</div>
        <div>密码：Passw0rd!</div>
      </div>
    </div>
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
    const redirect = (route.query.redirect as string) || '/projects'
    router.push(redirect)
  } catch {
    ElMessage.error('用户名或密码错误')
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
  background: linear-gradient(135deg, #0f2d4e 0%, #1a67a3 100%);
}
.login-card {
  width: 400px;
  padding: 36px 32px;
  background: #fff;
  border-radius: 8px;
  box-shadow: 0 12px 40px rgba(0, 0, 0, .25);
}
.brand-head { text-align: center; margin-bottom: 24px; }
.brand-logo {
  display: inline-block;
  background: var(--op-main);
  color: #fff;
  font-size: 20px;
  font-weight: 700;
  padding: 8px 18px;
  border-radius: 6px;
  margin-bottom: 12px;
}
.brand-title { font-size: 20px; font-weight: 700; color: var(--op-main-dark); }
.brand-sub { color: var(--op-gray-3); font-size: 13px; margin-top: 4px; }
.login-btn { width: 100%; }
.tips { margin-top: 16px; font-size: 12px; color: var(--op-gray-3); text-align: center; line-height: 1.7; }
</style>