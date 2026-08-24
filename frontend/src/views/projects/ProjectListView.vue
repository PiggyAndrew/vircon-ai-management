<template>
  <div class="project-list-layout">
    <!-- 对齐 OP: <nav id="main-menu" class="main-menu"> -->
    <nav id="main-menu" class="main-menu">
      <div id="menu-sidebar">
        <!-- 顶部容器（复刻 OP .main-menu--top-container） -->
        <div class="main-menu--top-container">
          <div class="main-menu--top-left">
            <button class="op-sidebar--back" title="返回" @click="router.push('/')">
              <el-icon><ArrowLeft /></el-icon>
            </button>
            <span class="op-sidebar--title">项目</span>
          </div>
          <div class="main-menu--top-right">
            <button id="menu-toggle--collapse-button" class="op-sidebar--toggle" title="隐藏项目菜单" disabled>
              <el-icon><Fold /></el-icon>
            </button>
          </div>
        </div>

        <!-- 分隔线（复刻 OP <hr class="main-menu--projects-divider">） -->
        <hr class="main-menu--projects-divider" role="presentation" aria-hidden="true" />

        <!-- 全局导航菜单（复刻 OP render_main_menu(:global_menu) → <ul class="menu_root open">） -->
        <ul class="menu_root open">
          <li class="main-menu-item">
            <div class="main-item-wrapper">
              <router-link to="/" class="op-menu--item">
                <el-icon class="op-menu--item-icon"><HomeFilled /></el-icon>
                <span class="op-menu--item-title"><span class="ellipsis">首页</span></span>
              </router-link>
            </div>
          </li>
          <li class="main-menu-item">
            <div class="main-item-wrapper">
              <router-link to="/projects" class="op-menu--item selected">
                <el-icon class="op-menu--item-icon"><Folder /></el-icon>
                <span class="op-menu--item-title"><span class="ellipsis">项目</span></span>
              </router-link>
            </div>
          </li>
          <li class="main-menu-item">
            <div class="main-item-wrapper">
              <router-link to="/activity" class="op-menu--item">
                <el-icon class="op-menu--item-icon"><Clock /></el-icon>
                <span class="op-menu--item-title"><span class="ellipsis">动态</span></span>
              </router-link>
            </div>
          </li>
          <li class="main-menu-item">
            <div class="main-item-wrapper">
              <router-link to="/work_packages" class="op-menu--item">
                <el-icon class="op-menu--item-icon"><List /></el-icon>
                <span class="op-menu--item-title"><span class="ellipsis">工作包</span></span>
              </router-link>
            </div>
          </li>
        </ul>

        <!-- 侧边栏子菜单（复刻 OP #sidebar → SubmenuComponent） -->
        <div id="sidebar">
          <OpSidebar :groups="sidebarGroups" :selected-key="activeView" searchable @select="onSidebarSelect" />
        </div>
      </div>
    </nav>

    <div class="project-list-content">
      <div class="toolbar">
        <div class="toolbar-left">
          <el-button v-if="canAdd" type="primary" @click="openCreate()">
            <el-icon style="margin-right: 4px"><Plus /></el-icon>新建项目
          </el-button>
          <el-button v-if="canAdd" @click="openCreate(true)">从模板新建</el-button>
        </div>
        <div class="toolbar-right">
          <el-input v-model="search" placeholder="搜索项目名称…" clearable size="default" style="width: 220px">
            <template #prefix><el-icon><Search /></el-icon></template>
          </el-input>
          <el-select v-model="statusFilter" placeholder="全部状态" clearable style="width: 140px">
            <el-option v-for="s in statusMap" :key="s.id" :label="s.name" :value="s.id" />
          </el-select>
        </div>
      </div>

      <el-card>
        <el-table :data="filteredProjects" v-loading="loading" row-key="id" @row-click="openProject">
          <el-table-column width="50">
            <template #default="{ row }">
              <el-icon
                v-if="activeView !== 'archived'"
                class="fav-star"
                :class="{ on: isFav(row.id) }"
                @click.stop="toggleFav(row)"
              ><StarFilled /></el-icon>
            </template>
          </el-table-column>
          <el-table-column prop="identifier" label="标识" width="120">
            <template #default="{ row }"><span class="identifier">{{ row.identifier }}</span></template>
          </el-table-column>
          <el-table-column prop="name" label="项目名称" min-width="180">
            <template #default="{ row }">
              <span class="pname">{{ row.name }}</span>
              <el-tag v-if="row.isTemplate" type="warning" size="small" style="margin-left: 6px">模板</el-tag>
              <el-tag v-if="row.isActive === false" type="info" size="small" style="margin-left: 6px">已归档</el-tag>
            </template>
          </el-table-column>
          <el-table-column label="甲方" prop="clientName" min-width="120" />
          <el-table-column label="状态" width="110">
            <template #default="{ row }">
              <el-tag :color="statusColor(row.statusId)" effect="dark" size="small">{{ statusName(row.statusId) }}</el-tag>
            </template>
          </el-table-column>
          <el-table-column label="生命周期" width="100">
            <template #default="{ row }">{{ phaseName(row.lifecyclePhaseId) }}</template>
          </el-table-column>
          <el-table-column label="工期" width="200">
            <template #default="{ row }">
              <span class="dates">{{ row.startDate || '-' }} ~ {{ row.dueDate || '长期' }}</span>
            </template>
          </el-table-column>
          <el-table-column label="成员" min-width="160">
            <template #default="{ row }">
              <el-tooltip v-if="(row.members || []).length" :content="(row.members || []).map((m: any) => m.displayName).join('、')">
                <div class="avatar-stack">
                  <el-avatar v-for="m in (row.members || []).slice(0, 4)" :key="m.userId" :size="22" class="stack-avatar">{{ m.displayName?.slice(0, 1) }}</el-avatar>
                  <span v-if="(row.members || []).length > 4" class="more-count">+{{ (row.members || []).length - 4 }}</span>
                </div>
              </el-tooltip>
              <span v-else class="dim">-</span>
            </template>
          </el-table-column>
          <el-table-column width="80" align="center">
            <template #default="{ row }">
              <el-dropdown trigger="click" @command="(c: string) => onRowCommand(c, row)" @click.stop>
                <el-icon class="row-more"><MoreFilled /></el-icon>
                <template #dropdown>
                  <el-dropdown-menu>
                    <el-dropdown-item v-if="canEdit" command="edit">编辑</el-dropdown-item>
                    <el-dropdown-item v-if="row.isActive !== false" command="archive" :disabled="row.isTemplate">归档</el-dropdown-item>
                    <el-dropdown-item v-else command="activate">激活</el-dropdown-item>
                    <el-dropdown-item command="delete" :disabled="row.isTemplate" divided>删除</el-dropdown-item>
                  </el-dropdown-menu>
                </template>
              </el-dropdown>
            </template>
          </el-table-column>
        </el-table>
      </el-card>

      <el-dialog v-model="createVisible" :title="fromTemplate ? '从模板新建项目' : '新建项目'" width="520px">
        <el-form :model="form" label-width="90px">
          <el-form-item label="项目标识" required>
            <el-input v-model="form.identifier" placeholder="如 DEMO-004" />
          </el-form-item>
          <el-form-item label="项目名称" required>
            <el-input v-model="form.name" />
          </el-form-item>
          <el-form-item label="甲方">
            <el-input v-model="form.clientName" />
          </el-form-item>
          <el-form-item v-if="fromTemplate" label="源模板">
            <el-select v-model="form.fromTemplateId" placeholder="选择模板项目" style="width: 100%">
              <el-option v-for="p in templates" :key="p.id" :label="p.name" :value="p.id" />
            </el-select>
          </el-form-item>
          <el-form-item label="开始日期">
            <el-date-picker v-model="form.startDate" type="date" value-format="YYYY-MM-DD" style="width: 100%" />
          </el-form-item>
          <el-form-item label="截止日期">
            <el-date-picker v-model="form.dueDate" type="date" value-format="YYYY-MM-DD" style="width: 100%" />
          </el-form-item>
        </el-form>
        <template #footer>
          <el-button @click="createVisible = false">取消</el-button>
          <el-button type="primary" @click="doCreate">创建</el-button>
        </template>
      </el-dialog>

      <el-dialog v-model="editVisible" title="编辑项目" width="520px">
        <el-form :model="editForm" label-width="90px">
          <el-form-item label="项目名称" required>
            <el-input v-model="editForm.name" />
          </el-form-item>
          <el-form-item label="甲方">
            <el-input v-model="editForm.clientName" />
          </el-form-item>
          <el-form-item label="状态">
            <el-select v-model="editForm.statusId" style="width: 100%">
              <el-option v-for="s in statusMap" :key="s.id" :label="s.name" :value="s.id" />
            </el-select>
          </el-form-item>
        </el-form>
        <template #footer>
          <el-button @click="editVisible = false">取消</el-button>
          <el-button type="primary" @click="doUpdate">保存</el-button>
        </template>
      </el-dialog>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import { projectApi, settingsApi } from '../../api'
import { useUserStore } from '../../stores/user'
import { useWorkspaceStore } from '../../stores/workspace'
import OpSidebar from '../../components/common/OpSidebar.vue'
import type { SidebarGroup } from '../../components/common/sidebar'

const router = useRouter()
const userStore = useUserStore()
const ws = useWorkspaceStore()

const projects = ref<any[]>([])
const templates = ref<any[]>([])
const loading = ref(false)
const createVisible = ref(false)
const editVisible = ref(false)
const fromTemplate = ref(false)
const form = ref<any>({})
const editForm = ref<any>({})

const search = ref('')
const statusFilter = ref<number>()
const activeView = ref('active')
const favs = ref<Set<number>>(new Set())

const statusMap = ref<any[]>([])
const phaseMap = ref<any[]>([])

const isAdmin = computed(() => userStore.role === 'CompanyAdmin')
const canAdd = computed(() => userStore.role === 'CompanyAdmin' || userStore.role === 'HkManager')
const canEdit = computed(() => userStore.role === 'CompanyAdmin' || userStore.role === 'HkManager')

const sidebarGroups = computed<SidebarGroup[]>(() => [
  {
    // 顶级：无 header，直接显示（对齐 OP ProjectQueries::Static）
    children: [
      { key: 'active', label: '活跃项目', icon: 'FolderOpened' },
      { key: 'my', label: '我的项目', icon: 'User' },
      { key: 'favorites', label: '收藏项目', icon: 'StarFilled' },
      ...(isAdmin.value ? [{ key: 'archived', label: '已归档项目', icon: 'Box' }] : [])
    ]
  },
  {
    // 嵌套组：我的列表（对齐 OP projects.lists.my_lists）
    header: '我的列表',
    children: [
      { key: 'my_recent', label: '最近查看' },
      { key: 'my_created', label: '我创建的' }
    ]
  },
  {
    // 嵌套组：共享（对齐 OP projects.lists.shared）
    header: '共享',
    children: [
      { key: 'shared_with_me', label: '与我共享' }
    ]
  },
  {
    // 嵌套组：状态（对齐 OP activerecord.attributes.project.status_code）
    header: '状态',
    children: [
      { key: 'on_track', label: '正常' },
      { key: 'off_track', label: '偏离' },
      { key: 'at_risk', label: '风险' }
    ]
  }
])

function onSidebarSelect(key: string) {
  activeView.value = key
}

const filteredProjects = computed(() => {
  let list = projects.value

  // 视图过滤（对齐 OpenProject sidebar）
  if (activeView.value === 'favorites') {
    list = list.filter((p) => isFav(p.id))
  } else if (activeView.value === 'my') {
    const uid = userStore.userId
    list = list.filter((p) => (p.members || []).some((m: any) => m.userId === uid))
  } else if (activeView.value === 'archived') {
    list = list.filter((p) => p.isActive === false)
  } else if (activeView.value === 'on_track') {
    // 正常：状态为"进行中"（StatusId=2）
    list = list.filter((p) => p.statusId === 2)
  } else if (activeView.value === 'off_track') {
    // 偏离：状态为"已暂停"（StatusId=3）
    list = list.filter((p) => p.statusId === 3)
  } else if (activeView.value === 'at_risk') {
    // 风险：状态为"已关闭"（StatusId=5）
    list = list.filter((p) => p.statusId === 5)
  } else {
    // active: 只显示活跃项目
    list = list.filter((p) => p.isActive !== false)
  }

  // 搜索/状态筛选
  if (search.value) {
    const q = search.value.toLowerCase()
    list = list.filter((p) => p.name.toLowerCase().includes(q) || (p.identifier || '').toLowerCase().includes(q) || (p.clientName || '').toLowerCase().includes(q))
  }
  if (statusFilter.value !== undefined) list = list.filter((p) => p.statusId === statusFilter.value)
  return list
})

const statusName = (id?: number) => statusMap.value.find((s) => s.id === id)?.name ?? ''
const statusColor = (id?: number) => statusMap.value.find((s) => s.id === id)?.color ?? '#909399'
const phaseName = (id?: number) => phaseMap.value.find((p) => p.id === id)?.name ?? ''

function isFav(id: number) { return favs.value.has(id) }
function toggleFav(row: any) {
  if (favs.value.has(row.id)) {
    favs.value.delete(row.id)
    projectApi.removeFavorite(row.id)
  } else {
    favs.value.add(row.id)
    projectApi.addFavorite(row.id)
  }
}

async function load() {
  loading.value = true
  const includeArchived = activeView.value === 'archived'
  const [ps, sts, phs] = await Promise.all([
    projectApi.listProjects(includeArchived),
    settingsApi.listProjectStatuses(),
    settingsApi.listLifecyclePhases()
  ])
  projects.value = ps
  templates.value = ps.filter((p) => p.isTemplate)
  statusMap.value = sts
  phaseMap.value = phs
  favs.value = new Set(ps.filter((p: any) => p.favorited).map((p: any) => p.id))
  loading.value = false
}

function openCreate(isTemplate = false) {
  fromTemplate.value = isTemplate
  form.value = {}
  createVisible.value = true
}

async function doCreate() {
  try {
    await projectApi.createProject(form.value)
    createVisible.value = false
    ElMessage.success('项目已创建')
    await load()
  } catch (e: any) {
    ElMessage.error(e.message)
  }
}

function onRowCommand(cmd: string, row: any) {
  if (cmd === 'edit') {
    editForm.value = { ...row }
    editVisible.value = true
  } else if (cmd === 'archive') {
    ElMessageBox.confirm(`确认归档项目「${row.name}」？归档后从活跃列表移除。`, '归档', { type: 'warning' }).then(async () => {
      await projectApi.archiveProject(row.id)
      ElMessage.success('已归档')
      load()
    }).catch(() => {})
  } else if (cmd === 'activate') {
    ElMessageBox.confirm(`确认激活项目「${row.name}」？`, '激活', { type: 'info' }).then(async () => {
      await projectApi.activateProject(row.id)
      ElMessage.success('已激活')
      load()
    }).catch(() => {})
  } else if (cmd === 'delete') {
    ElMessageBox.confirm(`确认删除项目「${row.name}」？此操作不可恢复。`, '删除', { type: 'error' }).then(async () => {
      await projectApi.deleteProject(row.id)
      ElMessage.success('已删除')
      load()
    }).catch(() => {})
  }
}

async function doUpdate() {
  await projectApi.updateProject(editForm.value.id, editForm.value)
  editVisible.value = false
  ElMessage.success('项目已保存')
  await load()
}

function openProject(row: any) {
  ws.setProject(row.id)
  ws.setTab('overview')
  router.push(`/projects/${row.id}/overview`)
}

onMounted(load)
</script>

<style scoped>
.project-list-layout { display: flex; gap: 0; height: 100%; }

/* ===== 侧边栏（复刻 OP <nav class="main-menu">） ===== */
.main-menu {
  width: var(--main-menu-width, 280px);
  min-width: var(--main-menu-width, 280px);
  overflow-x: hidden;
  overflow-y: hidden;
  border-right-style: solid;
  border-right-width: var(--main-menu-border-width, 1px);
  border-right-color: var(--main-menu-border-color, #EAEAEA);
  background-color: var(--main-menu-bg-color, #fff);
  flex-shrink: 0;
}

#menu-sidebar {
  display: flex;
  flex-direction: column;
  height: calc(100dvh - var(--header-height, 55px));
  overflow-y: auto;
  position: relative;
  padding: 0 var(--main-menu-x-spacing, 12px) var(--main-menu-x-spacing, 12px) var(--main-menu-x-spacing, 12px);
}

/* 顶部容器（复刻 OP .main-menu--top-container） */
.main-menu--top-container {
  position: sticky;
  top: 0;
  z-index: 1;
  background: var(--main-menu-bg-color, #fff);
  padding-top: 12px;
}
.main-menu--top-left {
  display: flex;
  align-items: center;
  overflow: hidden;
  gap: 4px;
}
.main-menu--top-right {
  display: flex;
  justify-content: flex-end;
}

.op-sidebar--back {
  display: flex;
  align-items: center;
  justify-content: center;
  width: 32px;
  height: 32px;
  border: none;
  border-radius: var(--borderRadius-medium, 4px);
  background: transparent;
  color: var(--main-menu-font-color, #333);
  cursor: pointer;
  flex-shrink: 0;
}
.op-sidebar--back:hover {
  background: var(--control-transparent-bgColor-hover, rgba(0, 0, 0, 0.04));
}
.op-sidebar--title {
  font-size: var(--main-menu-font-size, 14px);
  font-weight: var(--base-text-weight-bold, 600);
  color: var(--main-menu-font-color, #333);
  flex: 1;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}
.op-sidebar--toggle {
  display: flex;
  align-items: center;
  justify-content: center;
  width: 32px;
  height: 32px;
  border: none;
  border-radius: var(--borderRadius-medium, 4px);
  background: transparent;
  color: var(--main-menu-font-color, #333);
  cursor: pointer;
  flex-shrink: 0;
}
.op-sidebar--toggle:hover {
  background: var(--control-transparent-bgColor-hover, rgba(0, 0, 0, 0.04));
}

/* 分隔线（复刻 OP <hr class="main-menu--projects-divider">） */
.main-menu--projects-divider {
  background: var(--borderColor-neutral-muted, #EAEAEA);
  margin: 0.875rem 0;
  border: none;
  height: 1px;
  padding: 0;
}

/* ===== 主菜单树（复刻 OP render_main_menu → <ul class="menu_root">） ===== */
ul.menu_root {
  margin: 0;
  padding: 0;
  flex-grow: 1;
  list-style: none;
}
.menu_root > li,
.menu_root > li.main-menu-item {
  margin: 0;
  margin-bottom: 2px;
  padding: 0;
  float: none;
  list-style-type: none;
  white-space: nowrap;
  position: relative;
  min-height: 23px;
}

.main-item-wrapper {
  display: flex;
}

.op-menu--item {
  display: flex;
  align-items: center;
  text-decoration: none;
  line-height: var(--main-menu-item-height, 36px);
  position: relative;
  height: var(--main-menu-item-height, 36px);
  color: var(--main-menu-font-color, #333);
  font-family: var(--body-font-family, inherit);
  font-weight: normal;
  font-size: var(--main-menu-font-size, 14px);
  padding: 0 var(--main-menu-x-spacing, 12px);
  border: 1px solid transparent;
  border-radius: var(--borderRadius-medium, 4px);
  background: none;
  width: 100%;
  text-align: left;
  cursor: pointer;
  transition: background .12s, color .12s;
}
.op-menu--item:hover {
  background: var(--control-transparent-bgColor-hover, rgba(0, 0, 0, 0.04));
  color: var(--main-menu-font-color, #333);
  border-style: solid;
  border-color: var(--main-menu-hover-border-color, transparent);
  border-width: 1px 1px 1px 5px;
  padding-left: 8px;
}
.op-menu--item.selected {
  background: var(--control-transparent-bgColor-selected, rgba(0, 0, 0, 0.04));
  color: var(--main-menu-selected-font-color, #fff);
  border: 1px solid var(--main-menu-bg-selected-border, transparent);
  border-radius: var(--borderRadius-medium, 4px);
  border-left: 5px solid var(--main-menu-bg-selected-background, #175A8E) !important;
  padding-left: 8px;
}
.op-menu--item-icon {
  margin-right: 6px;
  font-size: 16px;
  flex-shrink: 0;
}
.op-menu--item-title {
  flex-grow: 1;
  display: inline-block;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
  text-decoration: none;
}
.ellipsis {
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

/* ===== #sidebar（复刻 OP #sidebar → SubmenuComponent） ===== */
#sidebar {
  flex-grow: 1;
  overflow: auto;
}
#sidebar:has(> *) {
  margin: 30px 0 0 0;
  padding: 0 17px 0 17px;
}

.project-list-content { flex: 1; min-width: 0; overflow-y: auto; overflow-x: hidden; padding: 0 16px 10px 16px; background-color: var(--body-background, #fff); }

.toolbar { display: flex; justify-content: space-between; align-items: center; margin: 12px 0; flex-wrap: wrap; gap: 8px; }
.toolbar-left, .toolbar-right { display: flex; align-items: center; gap: 8px; }
.fav-star { color: var(--op-gray-4); cursor: pointer; font-size: 16px; }
.fav-star.on { color: #f5c518; }
.identifier { font-family: monospace; color: var(--op-gray-2); font-size: 13px; }
.pname { font-weight: 500; }
.dates { color: var(--op-gray-2); font-size: 13px; }
.dim { color: var(--op-gray-3); }
.avatar-stack { display: flex; align-items: center; }
.stack-avatar { background: var(--op-main); color: #fff; margin-left: -6px; border: 2px solid #fff; }
.stack-avatar:first-child { margin-left: 0; }
.more-count { font-size: 12px; color: var(--op-gray-3); margin-left: 4px; }
.row-more { color: var(--op-gray-3); cursor: pointer; }
.row-more:hover { color: var(--op-main); }
</style>
