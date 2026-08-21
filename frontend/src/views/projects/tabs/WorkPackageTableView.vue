<template>
  <div class="wp-table">
    <!-- 工具栏：OpenProject 风格（新建 + 筛选 + 视图配置） -->
    <div class="toolbar">
      <div class="toolbar-left">
        <el-dropdown v-if="perm.has('add_work_packages')" trigger="click" @command="onNewCommand">
          <el-button type="primary" size="small">
            <el-icon style="margin-right: 4px"><Plus /></el-icon>新建
            <el-icon class="el-icon--right"><ArrowDown /></el-icon>
          </el-button>
          <template #dropdown>
            <el-dropdown-menu>
              <el-dropdown-item command="wp">新建工作包</el-dropdown-item>
              <el-dropdown-item command="sub">新建子工作包</el-dropdown-item>
            </el-dropdown-menu>
          </template>
        </el-dropdown>

        <el-button size="small" :type="filterCount > 0 ? 'primary' : ''" @click="filterVisible = !filterVisible">
          <el-icon style="margin-right: 4px"><Filter /></el-icon>筛选
          <el-badge v-if="filterCount > 0" :value="filterCount" type="primary" class="filter-badge" />
        </el-button>

        <el-button size="small" @click="openConfig">
          <el-icon style="margin-right: 4px"><Setting /></el-icon>视图配置
        </el-button>

        <el-divider direction="vertical" />
        <el-radio-group v-model="displayMode" size="small">
          <el-radio-button value="tree">层级</el-radio-button>
          <el-radio-button value="flat">平铺</el-radio-button>
          <el-radio-button value="group">分组</el-radio-button>
        </el-radio-group>

        <el-select v-model="groupBy" v-if="displayMode === 'group'" size="small" placeholder="分组依据" style="width: 130px">
          <el-option v-for="g in groupOptions" :key="g.key" :label="g.label" :value="g.key" />
        </el-select>
      </div>

      <div class="toolbar-right">
        <el-button size="small" @click="toggleAll">
          {{ allExpanded ? '全部折叠' : '全部展开' }}
        </el-button>
        <el-dropdown trigger="click" @command="onExport">
          <el-button size="small">
            <el-icon style="margin-right: 4px"><Download /></el-icon>导出
            <el-icon class="el-icon--right"><ArrowDown /></el-icon>
          </el-button>
          <template #dropdown>
            <el-dropdown-menu>
              <el-dropdown-item command="csv">导出 CSV</el-dropdown-item>
            </el-dropdown-menu>
          </template>
        </el-dropdown>
      </div>
    </div>

    <!-- 筛选面板 -->
    <el-collapse-transition>
      <div v-if="filterVisible" class="filter-panel">
        <el-form inline>
          <el-form-item label="状态">
            <el-select v-model="filters.statusId" placeholder="全部" clearable size="small" style="width: 110px" @change="load">
              <el-option v-for="s in statuses" :key="s.id" :label="s.name" :value="s.id" />
            </el-select>
          </el-form-item>
          <el-form-item label="类型">
            <el-select v-model="filters.typeId" placeholder="全部" clearable size="small" style="width: 110px" @change="load">
              <el-option v-for="t in types" :key="t.id" :label="t.name" :value="t.id" />
            </el-select>
          </el-form-item>
          <el-form-item label="负责人">
            <el-select v-model="filters.assigneeId" placeholder="全部" clearable size="small" style="width: 120px" @change="load">
              <el-option v-for="m in members" :key="m.userId" :label="m.displayName" :value="m.userId" />
            </el-select>
          </el-form-item>
          <el-form-item label="版本">
            <el-select v-model="filters.versionId" placeholder="全部" clearable size="small" style="width: 110px" @change="load">
              <el-option v-for="v in projectVersions" :key="v.id" :label="v.name" :value="v.id" />
            </el-select>
          </el-form-item>
          <el-form-item label="关键词">
            <el-input v-model="filters.search" placeholder="搜索标题…" clearable size="small" style="width: 160px" @change="load" @clear="load" />
          </el-form-item>
          <el-form-item>
            <el-button size="small" @click="resetFilters">重置</el-button>
          </el-form-item>
        </el-form>
      </div>
    </el-collapse-transition>

    <!-- 分组视图 -->
    <template v-if="displayMode === 'group'">
      <el-collapse :model-value="groupExpanded" class="group-views">
        <el-collapse-item v-for="g in groupRows" :key="g.key" :name="g.key">
          <template #title>
            <span class="group-title">{{ g.label }} <span class="group-count">({{ g.rows.length }})</span></span>
          </template>
          <el-table :data="g.rows" v-loading="loading" row-key="id" border :tree-props="{ children: 'children' }" size="small" @row-dblclick="onRowDblClick">
            <el-table-column v-for="col in visibleColumns" :key="col.key" :label="col.label" :width="col.width" :min-width="col.minWidth">
              <template #default="{ row }">
                <CellRenderer :col="col" :row="row" :statuses="statuses" :types="types" :priorities="priorities" :versions="projectVersions" :members="members" :perm="perm" @edit="load" />
              </template>
            </el-table-column>
          </el-table>
        </el-collapse-item>
      </el-collapse>
    </template>

    <!-- 表格 / 层级视图 -->
    <template v-else>
      <el-table
        :data="treeRows"
        v-loading="loading"
        row-key="id"
        border
        size="small"
        :tree-props="{ children: 'children' }"
        :default-expand-all="displayMode === 'tree' ? allExpanded : false"
        :expand-row-keys="expandedKeys"
        @row-click="onRowClick"
        @row-dblclick="onRowDblClick"
      >
        <el-table-column type="expand" width="28" v-if="displayMode === 'flat'">
          <template #default="{ row }">
            <div class="row-desc">{{ row.description || '（无描述）' }}</div>
          </template>
        </el-table-column>
        <el-table-column v-for="col in visibleColumns" :key="col.key" :label="col.label" :width="col.width" :min-width="col.minWidth" :sortable="col.sortable" :prop="col.sortProp">
          <template #default="{ row }">
            <CellRenderer :col="col" :row="row" :statuses="statuses" :types="types" :priorities="priorities" :versions="projectVersions" :members="members" :perm="perm" @edit="load" />
          </template>
        </el-table-column>
      </el-table>
    </template>

    <WorkPackageCreateDialog v-model="createVisible" :project-id="projectId" :parent-id="parentId" :types="types" :statuses="statuses" :priorities="priorities" :versions="projectVersions" :categories="projectCategories" :members="members" @created="load" />

    <!-- 视图配置弹窗 -->
    <el-dialog v-model="configVisible" title="配置视图" width="560px">
      <el-form label-width="90px">
        <el-form-item label="显示列">
          <el-checkbox-group v-model="selectedColumns">
            <el-checkbox v-for="c in allColumns" :key="c.key" :value="c.key">{{ c.label }}</el-checkbox>
          </el-checkbox-group>
        </el-form-item>
        <el-form-item label="排序">
          <el-select v-model="sortBy" style="width: 200px">
            <el-option v-for="c in allColumns" :key="c.key" :label="c.label" :value="c.key" />
          </el-select>
          <el-select v-model="sortOrder" style="width: 120px; margin-left: 8px">
            <el-option label="升序" value="ascending" />
            <el-option label="降序" value="descending" />
          </el-select>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="configVisible = false">取消</el-button>
        <el-button type="primary" @click="applyConfig">应用</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import { workPackageApi, settingsApi } from '../../../api'
import { usePermissionStore } from '../../../stores/permission'
import WorkPackageCreateDialog from '../../workpackages/WorkPackageCreateDialog.vue'
import CellRenderer from './WpCellRenderer.vue'

const props = defineProps<{ projectId: number }>()
const emit = defineEmits<{ (e: 'open-detail', id: number): void }>()
const perm = usePermissionStore()

const rows = ref<any[]>([])
const loading = ref(false)
const createVisible = ref(false)
const parentId = ref<number | undefined>(undefined)
const filterVisible = ref(false)
const configVisible = ref(false)
const displayMode = ref<'tree' | 'flat' | 'group'>('tree')
const groupBy = ref('statusId')
const allExpanded = ref(true)
const expandedKeys = ref<string[]>([])

const types = ref<any[]>([])
const statuses = ref<any[]>([])
const priorities = ref<any[]>([])
const projectVersions = ref<any[]>([])
const projectCategories = ref<any[]>([])
const members = ref<any[]>([])

const filters = ref<{ statusId?: number; typeId?: number; assigneeId?: string; versionId?: number; search?: string }>({})

const allColumns = [
  { key: 'subject', label: '主题', minWidth: 200, sortable: true, sortProp: 'subject' },
  { key: 'typeId', label: '类型', width: 90 },
  { key: 'statusId', label: '状态', width: 110, sortable: true, sortProp: 'statusId' },
  { key: 'priorityId', label: '优先级', width: 90, sortable: true, sortProp: 'priorityId' },
  { key: 'assigneeId', label: '负责人', width: 110, sortable: true, sortProp: 'assigneeName' },
  { key: 'startDate', label: '开始', width: 105, sortable: true, sortProp: 'startDate' },
  { key: 'dueDate', label: '截止', width: 105, sortable: true, sortProp: 'dueDate' },
  { key: 'percentDone', label: '进度', width: 120, sortable: true, sortProp: 'percentDone' },
  { key: 'hours', label: '预估/已记', width: 100 },
  { key: 'versionId', label: '版本', width: 90 },
  { key: 'categoryId', label: '类别', width: 90 }
]
const selectedColumns = ref<string[]>(['subject', 'typeId', 'statusId', 'priorityId', 'assigneeId', 'startDate', 'dueDate', 'percentDone', 'hours', 'versionId'])
const sortBy = ref('subject')
const sortOrder = ref<'ascending' | 'descending'>('ascending')

const visibleColumns = computed(() => allColumns.filter((c) => selectedColumns.value.includes(c.key)))

const filterCount = computed(() => Object.entries(filters.value).filter(([, v]) => v !== undefined && v !== '').length)
const groupOptions = [
  { key: 'statusId', label: '按状态' },
  { key: 'typeId', label: '按类型' },
  { key: 'priorityId', label: '按优先级' },
  { key: 'assigneeId', label: '按负责人' },
  { key: 'versionId', label: '按版本' }
]

function sortRows(list: any[]) {
  const key = sortBy.value
  const dir = sortOrder.value === 'ascending' ? 1 : -1
  return [...list].sort((a, b) => {
    const av = a[key] ?? ''
    const bv = b[key] ?? ''
    if (typeof av === 'number' && typeof bv === 'number') return (av - bv) * dir
    return String(av).localeCompare(String(bv), 'zh') * dir
  })
}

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

const treeRows = computed(() => {
  const sorted = sortRows(rows.value)
  return displayMode.value === 'flat' ? sorted : buildTree(sorted)
})

const groupRows = computed(() => {
  const map = new Map<string, any[]>()
  rows.value.forEach((w) => {
    let label = ''
    const v = w[groupBy.value]
    if (groupBy.value === 'statusId') label = statuses.value.find((s) => s.id === v)?.name ?? '未设置'
    else if (groupBy.value === 'typeId') label = types.value.find((t) => t.id === v)?.name ?? '未设置'
    else if (groupBy.value === 'priorityId') label = priorities.value.find((p) => p.id === v)?.name ?? '未设置'
    else if (groupBy.value === 'assigneeId') label = w.assigneeName || '未指派'
    else if (groupBy.value === 'versionId') label = projectVersions.value.find((x) => x.id === v)?.name ?? '未分配'
    if (!map.has(label)) map.set(label, [])
    map.get(label)!.push(w)
  })
  return [...map.entries()].map(([key, list]) => ({ key, label: key, rows: sortRows(list) }))
})
const groupExpanded = computed(() => groupRows.value.map((g) => g.key))

function onNewCommand() {
  parentId.value = undefined
  createVisible.value = true
}

function toggleAll() {
  allExpanded.value = !allExpanded.value
}

function resetFilters() {
  filters.value = {}
  load()
}

function onRowClick(row: any) {
  emit('open-detail', row.id)
}

function onRowDblClick(row: any) {
  emit('open-detail', row.id)
}

function openConfig() {
  configVisible.value = true
}

function applyConfig() {
  configVisible.value = false
}

function onExport(cmd: string) {
  if (cmd === 'csv') exportCsv()
}

function exportCsv() {
  const header = visibleColumns.value.map((c) => c.label).join(',')
  const lines = rows.value.map((w) =>
    visibleColumns.value.map((c) => {
      let v = w[c.key] ?? ''
      if (c.key === 'statusId') v = statuses.value.find((s) => s.id === w.statusId)?.name ?? ''
      if (c.key === 'typeId') v = types.value.find((t) => t.id === w.typeId)?.name ?? ''
      if (c.key === 'priorityId') v = priorities.value.find((p) => p.id === w.priorityId)?.name ?? ''
      if (c.key === 'versionId') v = projectVersions.value.find((x) => x.id === w.versionId)?.name ?? ''
      if (c.key === 'assigneeId') v = w.assigneeName || ''
      if (c.key === 'hours') v = `${w.loggedHours ?? 0}/${w.estimatedHours ?? '-'}`
      return `"${String(v).replace(/"/g, '""')}"`
    }).join(',')
  ).join('\n')
  const blob = new Blob([`\ufeff${header}\n${lines}`], { type: 'text/csv;charset=utf-8' })
  const url = URL.createObjectURL(blob)
  const a = document.createElement('a')
  a.href = url
  a.download = `workpackages-${props.projectId}.csv`
  a.click()
  URL.revokeObjectURL(url)
  ElMessage.success('已导出 CSV')
}

async function load() {
  loading.value = true
  const list = await workPackageApi.listWorkPackages({ projectId: props.projectId, ...filters.value })
  rows.value = list
  loading.value = false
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
.toolbar { display: flex; justify-content: space-between; align-items: center; gap: 8px; margin-bottom: 10px; }
.toolbar-left, .toolbar-right { display: flex; align-items: center; gap: 8px; }
.filter-badge { margin-left: 2px; }
.filter-panel { background: var(--op-bg-muted); border: 1px solid var(--op-border); border-radius: 4px; padding: 12px; margin-bottom: 10px; }
.group-views { margin-bottom: 10px; }
.group-title { font-size: 13px; font-weight: 600; }
.group-count { color: var(--op-gray-3); font-weight: 400; }
.row-desc { color: var(--op-gray-2); font-size: 13px; padding: 8px 16px; white-space: pre-wrap; }
</style>