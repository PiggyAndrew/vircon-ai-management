<template>
  <el-container class="layout">
    <el-aside width="210px" class="aside">
      <div class="logo">港深 BIM 系统</div>
      <el-menu :default-active="activePath" router background-color="#001529" text-color="#bfcbd9" active-text-color="#409eff">
        <el-menu-item v-for="m in visibleMenus" :key="m.path" :index="m.path">
          <el-icon><component :is="m.icon" /></el-icon>
          <span>{{ m.title }}</span>
        </el-menu-item>
      </el-menu>
    </el-aside>

    <el-container>
      <el-header class="header">
        <span class="page-title">{{ currentTitle }}</span>
        <div class="user-box">
          <span class="user">{{ store.displayName }}（{{ roleName }}）</span>
          <el-button link type="primary" @click="onLogout">退出</el-button>
        </div>
      </el-header>
      <el-main class="main">
        <router-view />
      </el-main>
    </el-container>
  </el-container>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { menus } from '../router'
import { useUserStore } from '../stores/user'

const store = useUserStore()
const route = useRoute()
const router = useRouter()

const roleNames: Record<string, string> = {
  CompanyAdmin: '公司管理员',
  HkManager: '香港经理',
  SzMember: '深圳建模',
  ClientViewer: '甲方'
}

const visibleMenus = computed(() => menus.filter((m) => m.roles.includes(store.role)))
const activePath = computed(() => route.path)
const currentTitle = computed(() => (route.meta.title as string) || '')
const roleName = computed(() => roleNames[store.role] || store.role)

function onLogout() {
  store.logout()
  router.push('/login')
}
</script>

<style scoped>
.layout {
  height: 100vh;
}
.aside {
  background-color: #001529;
}
.logo {
  height: 56px;
  line-height: 56px;
  text-align: center;
  color: #fff;
  font-size: 16px;
  font-weight: 600;
}
.aside :deep(.el-menu) {
  border-right: none;
}
.header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  border-bottom: 1px solid #eee;
}
.page-title {
  font-size: 16px;
  font-weight: 600;
}
.user-box {
  display: flex;
  align-items: center;
  gap: 8px;
}
.user {
  color: #666;
}
.main {
  background-color: #f5f7fa;
}
</style>
