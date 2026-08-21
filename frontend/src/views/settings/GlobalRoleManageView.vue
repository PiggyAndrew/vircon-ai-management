<template>
  <div class="global-roles">
    <div class="layout">
      <div class="left">
        <el-button type="primary" size="small" @click="openCreate" style="margin-bottom: 8px">新建全局角色</el-button>
        <div v-for="r in roles" :key="r.id" class="role-item" :class="{ active: r.id === currentId }" @click="select(r)">
          <div class="rname">{{ r.name }}</div>
          <div class="rbadge">
            <el-tag v-if="r.isBuiltin" size="small" type="info">内置</el-tag>
            <el-tag v-else size="small">{{ r.permissions.length }} 项权限</el-tag>
          </div>
        </div>
      </div>

      <div class="right">
        <template v-if="current">
          <div class="head">
            <h3>{{ current.name }}</h3>
            <div>
              <el-button size="small" type="primary" @click="save">保存权限</el-button>
              <el-button v-if="!current.isBuiltin" size="small" type="danger" @click="onDelete">删除</el-button>
            </div>
          </div>
          <p class="desc">{{ current.description }}</p>
          <div class="group">
            <div class="group-title">全局权限（不依赖项目，管理系统级能力，如“谁能做系统设置”）</div>
            <div class="checks">
              <el-checkbox
                v-for="p in permissionDefs"
                :key="p.key"
                :model-value="selectedPerms.has(p.key)"
                @change="(v: any) => toggle(p.key, v)"
              >{{ p.name }}</el-checkbox>
            </div>
          </div>
        </template>
        <el-empty v-else description="选择或新建一个全局角色" />
      </div>
    </div>

    <div class="assign-section">
      <div class="section-title">拥有该全局角色的用户（授予系统级权限）</div>
      <el-table :data="assignRows" border size="small">
        <el-table-column prop="displayName" label="用户" min-width="120" />
        <el-table-column prop="username" label="用户名" width="120" />
        <el-table-column label="全局角色" min-width="200">
          <template #default="{ row }">
            <el-select v-model="row.roleIds" multiple size="small" style="width: 100%" @change="saveAssign(row)">
              <el-option v-for="r in roles" :key="r.id" :label="r.name" :value="r.id" />
            </el-select>
          </template>
        </el-table-column>
      </el-table>
    </div>

    <el-dialog v-model="createVisible" title="新建全局角色" width="380px">
      <el-form :model="form" label-width="60px">
        <el-form-item label="名称" required><el-input v-model="form.name" /></el-form-item>
        <el-form-item label="描述"><el-input v-model="form.description" /></el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="createVisible = false">取消</el-button>
        <el-button type="primary" @click="onCreate">创建</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import { adminApi } from '../../api'
import type { GlobalPermissionKey } from '../../api/types'

const roles = ref<any[]>([])
const permissionDefs = ref<any[]>([])
const users = ref<any[]>([])
const assignments = ref<any[]>([])
const currentId = ref<number | null>(null)
const current = computed(() => roles.value.find((r) => r.id === currentId.value))
const selectedPerms = ref<Set<GlobalPermissionKey>>(new Set())
const createVisible = ref(false)
const form = ref<any>({})

const assignRows = computed(() =>
  users.value.map((u) => ({
    ...u,
    roleIds: assignments.value.find((a) => a.userId === u.id)?.globalRoleIds ?? []
  }))
)

function select(r: any) {
  currentId.value = r.id
  selectedPerms.value = new Set(r.permissions as GlobalPermissionKey[])
}

function toggle(key: GlobalPermissionKey, v: boolean) {
  if (v) selectedPerms.value.add(key)
  else selectedPerms.value.delete(key)
}

async function save() {
  await adminApi.updateGlobalRole(currentId.value!, { permissions: [...selectedPerms.value] })
  await load()
  ElMessage.success('已保存')
}

async function onDelete() {
  await adminApi.deleteGlobalRole(currentId.value!)
  currentId.value = null
  await load()
}

function openCreate() {
  form.value = {}
  createVisible.value = true
}

async function onCreate() {
  if (!form.value.name) return
  const r = await adminApi.createGlobalRole({ name: form.value.name, description: form.value.description, permissions: [] })
  createVisible.value = false
  await load()
  select(r)
}

async function saveAssign(row: any) {
  await adminApi.setUserGlobalRoles(row.userId, row.roleIds)
}

async function load() {
  roles.value = await adminApi.listGlobalRoles()
  permissionDefs.value = await adminApi.listGlobalPermissionDefs()
  users.value = await adminApi.listUsers()
  assignments.value = await Promise.all(users.value.map(async (u) => {
    const ids = await adminApi.getUserGlobalRoles(u.id)
    return { userId: u.id, globalRoleIds: ids }
  }))
  if (currentId.value === null && roles.value.length) select(roles.value[0])
}

onMounted(load)
</script>

<style scoped>
.layout { display: flex; gap: 24px; }
.left { width: 200px; flex-shrink: 0; }
.role-item { padding: 10px; border: 1px solid #ebeef5; border-radius: 6px; margin-bottom: 6px; cursor: pointer; }
.role-item.active { border-color: #409eff; background: #ecf5ff; }
.rname { font-weight: 600; margin-bottom: 4px; }
.right { flex: 1; }
.head { display: flex; justify-content: space-between; align-items: center; }
.desc { color: #999; font-size: 12px; }
.group { margin-top: 16px; }
.group-title { font-weight: 600; margin-bottom: 8px; }
.checks { display: flex; flex-wrap: wrap; gap: 6px 16px; }
.assign-section { margin-top: 28px; }
.section-title { font-weight: 600; margin-bottom: 8px; }
</style>
