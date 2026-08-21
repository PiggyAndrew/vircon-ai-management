<template>
  <div class="users">
    <div class="toolbar">
      <el-button type="primary" size="small" @click="openCreate">
        <el-icon style="margin-right: 4px"><Plus /></el-icon>新建用户
      </el-button>
    </div>
    <el-table :data="users" border size="small" v-loading="loading">
      <el-table-column label="用户" min-width="160">
        <template #default="{ row }">
          <div class="user-cell">
            <el-avatar :size="28" class="u-avatar">{{ row.displayName?.slice(0, 1) }}</el-avatar>
            <div class="u-info">
              <span class="u-name">{{ row.displayName }}</span>
              <span class="u-login">@{{ row.username }}</span>
            </div>
          </div>
        </template>
      </el-table-column>
      <el-table-column prop="email" label="邮箱" min-width="160" />
      <el-table-column label="状态" width="100">
        <template #default="{ row }">
          <el-tag :type="row.status === 'active' ? 'success' : row.status === 'locked' ? 'danger' : 'info'" size="small">
            {{ statusText(row.status) }}
          </el-tag>
        </template>
      </el-table-column>
      <el-table-column label="创建时间" width="160">
        <template #default="{ row }">{{ row.createdAt?.slice(0, 10) }}</template>
      </el-table-column>
      <el-table-column label="操作" width="160">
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
import { ElMessage, ElMessageBox } from 'element-plus'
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
  if (!form.value.username || !form.value.displayName) return ElMessage.warning('请填写用户名与显示名')
  try {
    await adminApi.createUser(form.value)
    createVisible.value = false
    ElMessage.success('用户已创建')
    await load()
  } catch (e: any) {
    ElMessage.error(e.message)
  }
}

async function toggleStatus(row: any) {
  await adminApi.updateUser(row.id, { status: row.status === 'active' ? 'locked' : 'active' })
  await load()
}

async function onDelete(row: any) {
  if (row.id === '1') return ElMessage.warning('系统管理员不可删除')
  await ElMessageBox.confirm(`确认删除用户「${row.displayName}」？`, '删除用户', { type: 'warning' })
  await adminApi.deleteUser(row.id)
  ElMessage.success('已删除')
  await load()
}

onMounted(load)
</script>

<style scoped>
.toolbar { margin-bottom: 10px; }
.user-cell { display: flex; align-items: center; gap: 8px; }
.u-avatar { background: var(--op-main); color: #fff; flex-shrink: 0; }
.u-info { display: flex; flex-direction: column; }
.u-name { font-size: 13px; font-weight: 500; }
.u-login { font-size: 12px; color: var(--op-gray-3); }
</style>