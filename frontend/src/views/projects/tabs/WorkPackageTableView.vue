<template>
  <div class="wp-table">
    <div class="toolbar">
      <el-button v-if="perm.has('add_work_packages')" type="primary" size="small" @click="openCreate()">新建工作包</el-button>
      <el-button v-if="perm.has('add_work_packages')" size="small" @click="openCreate()">新建子工作包</el-button>
      <el-select v-model="filters.statusId" placeholder="状态" clearable size="small" style="width: 120px" @change="load">
        <el-option v-for="s in statuses" :key="s.id" :label="s.name" :value="s.id" />
      </el-select>
      <el-select v-model="filters.typeId" placeholder="类型" clearable size="small" style="width: 120px" @change="load">
        <el-option v-for="t in types" :key="t.id" :label="t.name" :value="t.id" />
      </el-select>
      <el-select v-model="filters.assigneeId" placeholder="负责人" clearable size="small" style="width: 130px" @change="load">
        <el-option v-for="m in members" :key="m.userId" :label="m.displayName" :value="m.userId" />
      </el-select>
      <el-input v-model="filters.search" placeholder="搜索标题" clearable size="small" style="width: 160px" @change="load" />
    </div>

    <el-table :data="rows" v-loading="loading" row-key="id" border :tree-props="{ children: 'children' }" default-expand-all @row-click="onRowClick">
      <el-table-column prop="subject" label="主题" min-width="220">
        <template #default="{ row }">
          <span class="subject">{{ row.subject }}</span>
        </template>
      </el-table-column>
      <el-table-column label="类型" width="90">
        <template #default="{ row }">{{ typeName(row.typeId) }}</template>
      </el-table-column>
      <el-table-column label="状态" width="100">
        <template #default="{ row }">
          <el-tag :color="statusColor(row.statusId)" effect="dark" size="small">{{ statusName(row.statusId) }}</el-tag>
        </template>
      </el-table-column>
      <el-table-column label="优先级" width="80">
        <template #default="{ row }">{{ priorityName(row.priorityId) }}</template>
      </el-table-column>
      <el-table-column label="负责人" width="100">
        <template #default="{ row }">{{ row.assigneeName || '-' }}</template>
      </el-table-column>
      <el-table-column label="开始" width="100">
        <template #default="{ row }">{{ row.startDate?.slice(0, 10) }}</template>
      </el-table-column>
      <el-table-column label="截止" width="100">
        <template #default="{ row }">{{ row.dueDate?.slice(0, 10) }}</template>
      </el-table-column>
      <el-table-column label="进度" width="90">
        <template #default="{ row }">
          <el-progress :percentage="row.percentDone" :stroke-width="10" />
        </template>
      </el-table-column>
      <el-table-column label="预估/已记" width="100">
        <template #default="{ row }">{{ row.loggedHours ?? 0 }} / {{ row.estimatedHours ?? '-' }}h</template>
      </el-table-column>
      <el-table-column label="版本" width="80">
        <template #default="{ row }">{{ versionName(row.versionId) }}</template>
      </el-table-column>
    </el-table>

    <WorkPackageCreateDialog v-model="createVisible" :project-id="projectId" :parent-id="parentId" :types="types" :statuses="statuses" :priorities="priorities" :versions="projectVersions" :categories="projectCategories" :members="members" @created="load" />
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { workPackageApi, settingsApi } from '../../../api'
import { usePermissionStore } from '../../../stores/permission'
import WorkPackageCreateDialog from '../../workpackages/WorkPackageCreateDialog.vue'

const props = defineProps<{ projectId: number }>()
const emit = defineEmits<{ (e: 'open-detail', id: number): void }>()
const perm = usePermissionStore()

const rows = ref<any[]>([])
const loading = ref(false)
const createVisible = ref(false)
const parentId = ref<number | undefined>(undefined)

const types = ref<any[]>([])
const statuses = ref<any[]>([])
const priorities = ref<any[]>([])
const projectVersions = ref<any[]>([])
const projectCategories = ref<any[]>([])
const members = ref<any[]>([])

const filters = ref<{ statusId?: number; typeId?: number; assigneeId?: string; search?: string }>({})

const typeName = (id: number) => types.value.find((t) => t.id === id)?.name ?? ''
const statusName = (id: number) => statuses.value.find((s) => s.id === id)?.name ?? ''
const statusColor = (id: number) => statuses.value.find((s) => s.id === id)?.color ?? '#909399'
const priorityName = (id: number) => priorities.value.find((p) => p.id === id)?.name ?? ''
const versionName = (id?: number) => projectVersions.value.find((v) => v.id === id)?.name ?? ''

// 构建父子树
function buildTree(list: any[]): any[] {
  const map = new Map(list.map((w) => [w.id, { ...w, children: [] }]))
  const roots: any[] = []
  map.forEach((node) => {
    if (node.parentId && map.has(node.parentId)) {
      map.get(node.parentId)!.children.push(node)
    } else {
      roots.push(node)
    }
  })
  return roots
}

async function load() {
  loading.value = true
  const list = await workPackageApi.listWorkPackages({ projectId: props.projectId, ...filters.value })
  rows.value = buildTree(list)
  loading.value = false
}

function openCreate(withParent = false) {
  parentId.value = withParent ? undefined : undefined
  createVisible.value = true
}

function onRowClick(row: any) {
  emit('open-detail', row.id)
}

onMounted(async () => {
  const [ts, sts, prs, vers, cats, mems] = await Promise.all([
    settingsApi.listTypes(),
    settingsApi.listStatuses(),
    settingsApi.listPriorities(),
    settingsApi.listVersions(props.projectId),
    settingsApi.listCategories(props.projectId),
    workPackageApi.listMembers()
  ])
  types.value = ts
  statuses.value = sts
  priorities.value = prs
  projectVersions.value = vers
  projectCategories.value = cats
  members.value = mems
  await load()
})
</script>

<style scoped>
.toolbar {
  display: flex;
  gap: 8px;
  align-items: center;
  margin-bottom: 10px;
}
.subject {
  cursor: pointer;
  color: #409eff;
}
</style>
