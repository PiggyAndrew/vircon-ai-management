<template>
  <div class="members">
    <div class="toolbar">
      <el-button type="primary" size="small" @click="openAdd">添加成员</el-button>
    </div>
    <el-table :data="members" border size="small" v-loading="loading">
      <el-table-column prop="userDisplayName" label="成员" width="120" />
      <el-table-column label="角色" min-width="220">
        <template #default="{ row }">
          <el-select
            v-model="row.roleIds"
            multiple
            size="small"
            style="width: 100%"
            @change="(v: any) => onRoleChange(row, v)"
          >
            <el-option v-for="r in roles" :key="r.id" :label="r.name" :value="r.id" />
          </el-select>
        </template>
      </el-table-column>
      <el-table-column label="权限摘要" min-width="200">
        <template #default="{ row }">
          <el-tag v-for="rn in roleNamesOf(row)" :key="rn" size="small" style="margin-right: 4px">{{ rn }}</el-tag>
        </template>
      </el-table-column>
      <el-table-column label="操作" width="80">
        <template #default="{ row }">
          <el-button link type="danger" size="small" @click="onRemove(row)">移除</el-button>
        </template>
      </el-table-column>
    </el-table>

    <el-dialog v-model="addVisible" title="添加成员" width="420px">
      <el-form label-width="60px">
        <el-form-item label="用户">
          <el-select v-model="addForm.userId" style="width: 100%" filterable>
            <el-option v-for="u in availableUsers" :key="u.id" :label="`${u.displayName} (${u.username})`" :value="u.id" />
          </el-select>
        </el-form-item>
        <el-form-item label="角色">
          <el-select v-model="addForm.roleIds" multiple style="width: 100%">
            <el-option v-for="r in roles" :key="r.id" :label="r.name" :value="r.id" />
          </el-select>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="addVisible = false">取消</el-button>
        <el-button type="primary" @click="onAdd">添加</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { adminApi } from '../../../api'

const props = defineProps<{ projectId: number }>()

const members = ref<any[]>([])
const roles = ref<any[]>([])
const allUsers = ref<any[]>([])
const loading = ref(false)
const addVisible = ref(false)
const addForm = ref<any>({ userId: undefined, roleIds: [] })

const availableUsers = computed(() => allUsers.value.filter((u) => !members.value.some((m) => m.userId === u.id)))

const roleNamesOf = (row: any) => row.roleIds.map((id: number) => roles.value.find((r) => r.id === id)?.name).filter(Boolean)

async function load() {
  loading.value = true
  const [ms, rs, us] = await Promise.all([
    adminApi.listProjectMembers(props.projectId),
    adminApi.listRoles(),
    adminApi.listUsers()
  ])
  members.value = ms
  roles.value = rs
  allUsers.value = us
  loading.value = false
}

function openAdd() {
  addForm.value = { userId: undefined, roleIds: [] }
  addVisible.value = true
}

async function onAdd() {
  if (!addForm.value.userId || !addForm.value.roleIds.length) return
  await adminApi.addProjectMember(props.projectId, addForm.value.userId, addForm.value.roleIds)
  addVisible.value = false
  await load()
}

async function onRoleChange(row: any, roleIds: number[]) {
  await adminApi.updateProjectMemberRoles(props.projectId, row.userId, roleIds)
}

async function onRemove(row: any) {
  await adminApi.removeProjectMember(props.projectId, row.userId)
  await load()
}

onMounted(load)
</script>

<style scoped>
.toolbar { margin-bottom: 10px; }
</style>
