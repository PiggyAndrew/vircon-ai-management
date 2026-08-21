<template>
  <div class="users">
    <div class="toolbar">
      <el-button type="primary" size="small" @click="openCreate">新建用户</el-button>
    </div>
    <el-table :data="users" border size="small" v-loading="loading">
      <el-table-column prop="username" label="用户名" width="120" />
      <el-table-column prop="displayName" label="显示名" min-width="120" />
      <el-table-column prop="email" label="邮箱" min-width="160" />
      <el-table-column label="状态" width="90">
        <template #default="{ row }">
          <el-tag :type="row.status === 'active' ? 'success' : row.status === 'locked' ? 'danger' : 'info'" size="small">
            {{ statusText(row.status) }}
          </el-tag>
        </template>
      </el-table-column>
      <el-table-column label="操作" width="180">
        <template #default="{ row }">
          <el-button link size="small" @click="toggleStatus(row)">{{ row.status === 'active' ? '停用' : '启用' }}</el-button>
          <el-button link type="danger" size="small" @click="onDelete(row)">删除</el-button>
        </template>
      </el-table-column>
    </el-table>

    <el-dialog v-model="createVisible" title="新建用户" width="420px">
      <el-form :model="form" label-width="70px">
        <el-form-item label="用户名" required><el-input v-model="form.username" /></el-form-item>
        <el-form-item label="显示名" required><el-input v-model="form.displayName" /></el-form-item>
        <el-form-item label="邮箱"><el-input v-model="form.email" /></el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="createVisible = false">取消</el-button>
        <el-button type="primary" @click="onCreate">创建</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import { adminApi } from '../../api'

const users = ref<any[]>([])
const loading = ref(false)
const createVisible = ref(false)
const form = ref<any>({})

const statusText = (s: string) => ({ active: '启用', locked: '停用', invited: '待激活' }[s] || s)

async function load() {
  loading.value = true
  users.value = await adminApi.listUsers()
  loading.value = false
}

function openCreate() {
  form.value = {}
  createVisible.value = true
}

async function onCreate() {
  if (!form.value.username || !form.value.displayName) return
  await adminApi.createUser(form.value)
  createVisible.value = false
  await load()
}

async function toggleStatus(row: any) {
  await adminApi.updateUser(row.id, { status: row.status === 'active' ? 'locked' : 'active' })
  await load()
}

async function onDelete(row: any) {
  if (row.id === '1') return ElMessage.warning('系统管理员不可删除')
  await adminApi.deleteUser(row.id)
  await load()
}

onMounted(load)
</script>

<style scoped>
.toolbar { margin-bottom: 10px; }
</style>
