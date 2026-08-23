<template>
  <div class="members-layout">
    <OpSidebar
      :groups="sidebarGroups"
      :selected-key="activeFilter"
      @select="onSidebarSelect"
    />

    <div class="members-content">
      <div class="toolbar">
        <el-button v-if="canManage" type="primary" size="small" @click="openAdd">
          <el-icon style="margin-right: 4px"><Plus /></el-icon>添加成员
        </el-button>
      </div>
      <el-table :data="members" border size="small" v-loading="loading">
        <el-table-column label="成员" width="180">
          <template #default="{ row }">
            <div class="member-cell">
              <el-avatar :size="28" class="member-avatar">{{ row.userDisplayName?.slice(0, 1) }}</el-avatar>
              <span class="member-name">{{ row.userDisplayName }}</span>
            </div>
          </template>
        </el-table-column>
        <el-table-column label="角色" min-width="240">
          <template #default="{ row }">
            <el-select
              v-model="row.roleIds"
              multiple
              size="small"
              style="width: 100%"
              :disabled="!canManage"
              @change="(v: any) => onRoleChange(row, v)"
            >
              <el-option v-for="r in roles" :key="r.id" :label="r.name" :value="r.id" />
            </el-select>
          </template>
        </el-table-column>
        <el-table-column label="权限摘要" min-width="220">
          <template #default="{ row }">
            <el-tag v-for="rn in roleNamesOf(row)" :key="rn" size="small" effect="plain" style="margin-right: 4px">{{ rn }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="操作" width="80" align="center">
          <template #default="{ row }">
            <el-button v-if="canManage" link type="danger" size="small" @click="onRemove(row)">移除</el-button>
          </template>
        </el-table-column>
      </el-table>

      <el-dialog v-model="addVisible" title="添加成员" width="420px">
        <el-form label-width="60px">
          <el-form-item label="用户" required>
            <el-select v-model="addForm.userId" filterable style="width: 100%" placeholder="选择用户">
              <el-option v-for="u in availableUsers" :key="u.userId" :label="`${u.displayName} (${u.username})`" :value="u.userId" />
            </el-select>
          </el-form-item>
          <el-form-item label="角色" required>
            <el-select v-model="addForm.roleIds" multiple style="width: 100%" placeholder="至少选择一个角色">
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
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { adminApi, projectApi } from '../../../api'
import { useUserStore } from '../../../stores/user'
import OpSidebar from '../../../components/common/OpSidebar.vue'
import type { SidebarGroup } from '../../../components/common/sidebar'

const props = defineProps<{ projectId: number }>()

const members = ref<any[]>([])
const roles = ref<any[]>([])
const allUsers = ref<any[]>([])
const loading = ref(false)
const addVisible = ref(false)
const addForm = ref<any>({ userId: undefined, roleIds: [] })
const userStore = useUserStore()

const activeFilter = ref('all')

const sidebarGroups = computed<SidebarGroup[]>(() => [
  {
    // 顶级：用户状态
    children: [
      { key: 'all', label: '所有成员', icon: 'UserFilled' },
      { key: 'locked', label: '已锁定' },
      { key: 'invited', label: '已邀请' }
    ]
  },
  {
    // 嵌套组：按角色
    header: '项目角色',
    children: roles.value.map((r: any) => ({
      key: `role_${r.id}`,
      label: r.name
    }))
  },
  {
    // 嵌套组：按分组
    header: '项目分组',
    children: []
  }
])

const canManage = computed(() => userStore.role === 'CompanyAdmin' || userStore.role === 'HkManager')
const availableUsers = computed(() => allUsers.value.filter((u) => !members.value.some((m) => m.userId === u.userId)))

const roleNamesOf = (row: any) => row.roleIds.map((id: number) => roles.value.find((r: any) => r.id === id)?.name).filter(Boolean)

function onSidebarSelect(key: string) {
  activeFilter.value = key
}

async function load() {
  loading.value = true
  const [ms, rs, us] = await Promise.all([
    adminApi.listProjectMembers(props.projectId),
    adminApi.listRoles(),
    projectApi.listAssignableUsers()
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
  if (!addForm.value.userId) return ElMessage.warning('请选择用户')
  if (!addForm.value.roleIds.length) return ElMessage.warning('请选择至少一个角色')
  await adminApi.addProjectMember(props.projectId, addForm.value.userId, addForm.value.roleIds)
  addVisible.value = false
  ElMessage.success('成员已添加')
  await load()
}

async function onRoleChange(row: any, roleIds: number[]) {
  await adminApi.updateProjectMemberRoles(props.projectId, row.userId, roleIds)
  ElMessage.success('角色已更新')
}

async function onRemove(row: any) {
  await ElMessageBox.confirm(`确认移除成员「${row.userDisplayName}」？`, '移除成员', { type: 'warning' })
  await adminApi.removeProjectMember(props.projectId, row.userId)
  ElMessage.success('已移除')
  await load()
}

onMounted(load)
</script>

<style scoped>
.members-layout { display: flex; gap: 0; min-height: 480px; }
.members-content { flex: 1; padding: 0 0 0 20px; }
.toolbar { margin-bottom: 10px; }
.member-cell { display: flex; align-items: center; gap: 8px; }
.member-avatar { background: var(--op-main); color: #fff; flex-shrink: 0; }
.member-name { font-size: 13px; }
</style>