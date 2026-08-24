<template>
  <div class="op-app">
    <!-- 顶栏：严格复刻 OpenProject op-topbar -->
    <!-- 顶栏：严格复刻 OpenProject topbar 三段结构 -->
    <header class="op-topbar">
      <!-- 左侧：render_top_menu_left → <ul class="op-app-menu op-app-menu--left"> -->
      <ul class="op-app-menu op-app-menu--left">
        <!-- render_module_top_menu_node → 华夫格 -->
        <li class="op-app-menu--item">
          <button class="op-app-menu--item-action op-app-menu--waffle" title="模块菜单">
            <el-icon :size="18"><Grid /></el-icon>
          </button>
        </li>
        <!-- render_logo -->
        <li class="op-app-menu--item">
          <router-link to="/projects" class="op-logo--link">
            <span class="op-logo--text">港深 BIM</span>
          </router-link>
        </li>
      </ul>

      <!-- 中间：render_top_menu_center → <div class="op-app-search"> -->
      <div class="op-app-search">
        <el-input
          v-model="searchText"
          placeholder="搜索工作包…"
          clearable
          size="small"
          class="op-app-search--input"
          @keyup.enter="onSearch"
        >
          <template #prefix><el-icon><Search /></el-icon></template>
        </el-input>
      </div>

      <!-- 右侧：render_top_menu_right → <ul class="op-app-menu op-app-menu--right"> -->
      <ul class="op-app-menu op-app-menu--right">
        <li class="op-app-menu--item">
          <button class="op-app-menu--item-action" title="快速添加">
            <el-icon><Plus /></el-icon>
          </button>
        </li>
        <li class="op-app-menu--item">
          <button class="op-app-menu--item-action" title="通知">
            <el-icon><Bell /></el-icon>
          </button>
        </li>
        <li class="op-app-menu--item">
          <button class="op-app-menu--item-action" title="帮助">
            <el-icon><QuestionFilled /></el-icon>
          </button>
        </li>
        <li class="op-app-menu--item">
          <el-dropdown trigger="click" @command="onUserCommand">
            <button class="op-app-menu--item-action op-app-header--user-menu-button">
              <el-avatar :size="28" class="op-top-menu-user-avatar">{{ store.displayName?.slice(0, 1) }}</el-avatar>
            </button>
            <template #dropdown>
              <el-dropdown-menu>
                <el-dropdown-item disabled>{{ roleName }}</el-dropdown-item>
                <el-dropdown-item divided command="logout">退出登录</el-dropdown-item>
              </el-dropdown-menu>
            </template>
          </el-dropdown>
        </li>
      </ul>
    </header>

    <!-- 主体：对齐 OpenProject op-body 结构 -->
    <div class="op-body" :class="{ 'op-body--collapsed': !sidebarExpanded }">
      <!-- 对齐 OP: <nav id="main-menu" class="main-menu">（唯一侧边栏，/projects 与项目详情共用） -->
      <nav v-if="showSidebar" id="main-menu" class="main-menu">
        <!-- 对齐 OP: <div id="menu-sidebar"> -->
        <div id="menu-sidebar">
          <!-- 顶部容器（对齐 OP .main-menu--top-container） -->
          <div class="main-menu--top-container">
            <!-- 对齐 OP Primer FlexLayout(align_items:center, pt:3) -->
            <div class="main-menu--top-left">
              <!-- 返回按钮：项目列表页回首页，项目详情页回项目列表 -->
              <button
                class="op-sidebar--back"
                :title="isProjectList ? '返回首页' : '返回项目列表'"
                @click="router.push(isProjectList ? '/' : '/projects')"
              >
                <el-icon><ArrowLeft /></el-icon>
              </button>

              <!-- 项目列表页：标题；项目详情页：项目选择器 -->
              <div v-if="isProjectList" class="op-sidebar--title">项目</div>
              <div v-else class="op-sidebar--project-select">
                <el-dropdown trigger="click" @command="onProjectSwitch" placement="bottom-start">
                  <button class="op-sidebar--project-trigger" title="选择项目">
                    <span class="op-sidebar--project-trigger-label">{{ currentProjectName || '选择项目' }}</span>
                    <el-icon class="op-sidebar--project-trigger-icon"><ArrowDown /></el-icon>
                  </button>
                  <template #dropdown>
                    <el-dropdown-menu>
                      <el-dropdown-item v-for="p in projectOptions" :key="p.id" :command="String(p.id)">
                        <span class="op-sidebar--project-identifier">{{ p.identifier }}</span>
                        <span class="op-sidebar--project-name">{{ p.name }}</span>
                      </el-dropdown-item>
                    </el-dropdown-menu>
                  </template>
                </el-dropdown>
              </div>
            </div>

            <div class="main-menu--top-right">
              <!-- 折叠按钮（对齐 OP MainMenuToggleComponent） -->
              <button
                id="menu-toggle--collapse-button"
                class="op-sidebar--toggle"
                title="隐藏项目菜单"
                @click="sidebarExpanded = false"
              >
                <el-icon><Fold /></el-icon>
              </button>
            </div>
          </div>

          <!-- 分隔线（对齐 OP <hr class="main-menu--projects-divider">） -->
          <hr class="main-menu--projects-divider" role="presentation" aria-hidden="true" />

          <!-- 全局导航菜单（对齐 OP render_main_menu → <ul class="menu_root open">，全站唯一一份） -->
          <ul class="menu_root open">
            <li v-for="item in globalMenuItems" :key="item.key" class="main-menu-item">
              <div class="main-item-wrapper">
                <router-link
                  :to="item.route"
                  class="op-menu--item"
                  :class="{ 'selected': isGlobalMenuActive(item.key) }"
                >
                  <el-icon class="op-menu--item-icon"><component :is="item.icon" /></el-icon>
                  <span class="op-menu--item-title"><span class="ellipsis">{{ item.label }}</span></span>
                </router-link>
              </div>
            </li>
          </ul>

          <!-- 侧边栏子菜单内容（对齐 OP #sidebar，按上下文切换：项目列表 / 项目模块） -->
          <div id="sidebar">
            <OpSidebar
              v-if="isProjectList"
              :groups="projectListGroups"
              :selected-key="projectListView"
              searchable
              @select="onProjectListSelect"
            />
            <OpSidebar
              v-else
              :groups="projectMenuGroups"
              :selected-key="activeProjectMenu"
              searchable
              @select="onProjectMenuSelect"
            />
          </div>
        </div>
      </nav>

      <!-- 侧边栏展开按钮（对齐 OP #menu-toggle--expand-button） -->
      <button
        v-if="showSidebar && !sidebarExpanded"
        id="menu-toggle--expand-button"
        class="op-sidebar--expand"
        title="显示项目菜单"
        @click="sidebarExpanded = true"
      >
        <el-icon><Expand /></el-icon>
      </button>

      <main id="content-wrapper" class="content-wrapper">
        <div id="content" class="content">
          <router-view />
        </div>
      </main>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'
import { useUserStore } from '../stores/user'
import { useProjectModulesStore } from '../stores/projectModules'
import { projectApi } from '../api'
import OpSidebar from '../components/common/OpSidebar.vue'
import type { SidebarGroup } from '../components/common/sidebar'

const store = useUserStore()
const modulesStore = useProjectModulesStore()
const route = useRoute()
const router = useRouter()

const roleNames: Record<string, string> = {
  CompanyAdmin: '公司管理员',
  HkManager: '香港经理',
  SzMember: '深圳建模',
  ClientViewer: '甲方'
}
const roleName = computed(() => roleNames[store.role] || store.role)

const projects = ref<any[]>([])
const searchText = ref('')
const sidebarExpanded = ref(true)

const globalMenuItems = [
  { key: 'home', label: '首页', icon: 'HomeFilled', route: '/' },
  { key: 'my_page', label: '我的页面', icon: 'User', route: '/my/page' },
  { key: 'projects', label: '项目', icon: 'Folder', route: '/projects' },
  { key: 'activity', label: '动态', icon: 'Clock', route: '/activity' },
  { key: 'work_packages', label: '工作包', icon: 'List', route: '/work_packages' },
  { key: 'news', label: '新闻', icon: 'Bell', route: '/news' }
]

function isGlobalMenuActive(key: string): boolean {
  if (key === 'projects') return route.path.startsWith('/projects')
  if (key === 'home') return route.path === '/'
  return false
}

const projectMenus = [
  { name: 'overview', label: '概览', icon: 'HomeFilled', core: true },
  { name: 'table', label: '工作包', icon: 'List', module: 'work_package_tracking' },
  { name: 'gantt', label: '甘特图', icon: 'TrendCharts', module: 'work_package_tracking' },
  { name: 'board', label: '看板', icon: 'Grid', module: 'board_view' },
  { name: 'calendar', label: '日历', icon: 'Calendar', module: 'calendar_view' },
  { name: 'roadmap', label: '路线图', icon: 'MapLocation', module: 'work_package_tracking' },
  { name: 'time', label: '时间追踪', icon: 'Clock', module: 'costs' },
  { name: 'wiki', label: 'Wiki', icon: 'Document', module: 'wiki' },
  { name: 'members', label: '成员', icon: 'UserFilled', core: true },
  { name: 'settings', label: '项目设置', icon: 'Setting', core: true, roles: ['CompanyAdmin', 'HkManager'] }
]

const visibleProjectMenus = computed(() =>
  projectMenus.filter((m) => {
    if (m.roles && !m.roles.includes(store.role)) return false
    if (m.core) return true
    return modulesStore.modules.includes(m.module || '')
  })
)

const projectMenuGroups = computed<SidebarGroup[]>(() => [{
  header: '项目',
  children: visibleProjectMenus.value.map((m) => ({
    key: m.name,
    label: m.label,
    icon: m.icon,
    route: `/projects/${currentProjectId.value}/${m.name}`
  }))
}])

const activeProjectMenu = computed(() => {
  const segs = route.path.split('/')
  return segs[3] || 'overview'
})

function onProjectMenuSelect(key: string) {
  router.push(`/projects/${currentProjectId.value}/${key}`)
}

const currentProjectId = computed(() => Number(route.params.id) || null)
const isProjectList = computed(() => route.path === '/projects')
const isProjectDetail = computed(() => /^\/projects\/\d+(\/|$)/.test(route.path))
const showSidebar = computed(() => isProjectList.value || isProjectDetail.value)
const projectOptions = computed(() => projects.value.map((p) => ({ id: p.id, identifier: p.identifier, name: p.name })))
const currentProjectName = computed(() => {
  const p = projects.value.find((p) => p.id === currentProjectId.value)
  return p?.name || ''
})

/* ===== 项目列表页子菜单（对齐 OP projects 页 SubmenuComponent） ===== */
const isAdmin = computed(() => store.role === 'CompanyAdmin')

const projectListGroups = computed<SidebarGroup[]>(() => [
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
    header: '我的列表',
    children: [
      { key: 'my_recent', label: '最近查看' },
      { key: 'my_created', label: '我创建的' }
    ]
  },
  {
    header: '共享',
    children: [
      { key: 'shared_with_me', label: '与我共享' }
    ]
  },
  {
    header: '状态',
    children: [
      { key: 'on_track', label: '正常' },
      { key: 'off_track', label: '偏离' },
      { key: 'at_risk', label: '风险' }
    ]
  }
])

/** 项目列表页当前选中视图（来自 /projects?view=xxx） */
const projectListView = computed(() => {
  const v = route.query.view
  return typeof v === 'string' && v ? v : 'active'
})

function onProjectListSelect(key: string) {
  router.push({ path: '/projects', query: { view: key } })
}

function onProjectSwitch(val: string | undefined) {
  if (!val) {
    router.push('/projects')
    return
  }
  router.push(`/projects/${val}/overview`)
}

function onSearch() {
  const q = searchText.value.trim()
  if (!q) return
  ElMessage.info(`全局搜索（跨项目工作包）已开启，当前 mock 仅支持项目内搜索。`)
}

function onUserCommand(cmd: string) {
  if (cmd === 'logout') {
    store.logout()
    router.push('/login')
  }
}

onMounted(async () => {
  projects.value = await projectApi.listProjects()
  if (currentProjectId.value) await modulesStore.fetch(currentProjectId.value)
})

watch(currentProjectId, (id) => { if (id) modulesStore.fetch(id) })
</script>

<style scoped>
/* ===== 整体布局（复刻 OP base.html.erb #main） ===== */
.op-app {
  height: 100vh;
  display: flex;
  flex-direction: column;
}

/* ===== 顶栏（复刻 OP .op-topbar） ===== */
.op-topbar {
  height: var(--header-height, 55px);
  display: flex;
  align-items: center;
  background: var(--header-bg-color, #1A67A3);
  border-bottom: var(--header-border-bottom-width, 0) solid var(--header-border-bottom-color, #155282);
  flex-shrink: 0;
  z-index: 100;
}

.op-app-menu--left {
  display: flex;
  align-items: center;
  list-style: none;
  margin: 0;
  padding: 0 8px;
  gap: 2px;
  flex-shrink: 0;
}

.op-logo--link {
  display: flex;
  align-items: center;
  text-decoration: none;
}
.op-logo--text {
  font-size: 18px;
  font-weight: 700;
  color: var(--header-item-font-color, #FFFFFF);
  white-space: nowrap;
}

.op-app-search {
  flex: 1;
  display: flex;
  justify-content: center;
  padding: 0 16px;
}
.op-app-search--input {
  width: 100%;
  max-width: 400px;
  --el-input-bg-color: rgba(255, 255, 255, 0.15);
  --el-input-border-color: transparent;
  --el-input-text-color: #FFFFFF;
  --el-input-placeholder-color: rgba(255, 255, 255, 0.7);
  --el-input-hover-border-color: rgba(255, 255, 255, 0.3);
  --el-input-focus-border-color: rgba(255, 255, 255, 0.5);
}
.op-app-search--input :deep(.el-input__wrapper) {
  background: rgba(255, 255, 255, 0.15);
  border-color: transparent;
  box-shadow: none;
}
.op-app-search--input :deep(.el-input__wrapper:hover) {
  background: rgba(255, 255, 255, 0.2);
}
.op-app-search--input :deep(.el-input__wrapper.is-focus) {
  background: rgba(255, 255, 255, 0.25);
  border-color: rgba(255, 255, 255, 0.3);
  box-shadow: none;
}
.op-app-search--input :deep(.el-input__inner) {
  color: #FFFFFF;
}
.op-app-search--input :deep(.el-input__inner::placeholder) {
  color: rgba(255, 255, 255, 0.7);
}
.op-app-search--input :deep(.el-input__prefix .el-icon) {
  color: rgba(255, 255, 255, 0.7);
}

.op-app-menu--right {
  display: flex;
  align-items: center;
  list-style: none;
  margin: 0;
  padding: 0 8px;
  gap: 0;
  flex-shrink: 0;
}

.op-app-menu {
  display: flex;
  align-items: center;
  list-style: none;
  margin: 0;
  padding: 0;
  gap: 0;
}
.op-app-menu--item { margin: 0; }

.op-app-menu--item-action {
  display: flex;
  align-items: center;
  justify-content: center;
  width: 36px;
  height: 36px;
  padding: 0;
  border: 1px solid transparent;
  border-radius: var(--borderRadius-medium, 4px);
  background: transparent;
  color: var(--header-item-font-color, #FFFFFF);
  cursor: pointer;
  transition: background .12s, color .12s;
}
.op-app-menu--item-action:hover {
  background: rgba(255, 255, 255, 0.15);
  color: var(--header-item-font-hover-color, #FFFFFF);
}

.op-app-menu--waffle { width: 40px; height: 40px; }

.op-top-menu-user-avatar {
  background: rgba(255, 255, 255, 0.2);
  color: #fff;
}
.op-app-header--user-menu-button {
  padding: 2px;
  border: none;
  background: transparent;
  cursor: pointer;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
}
.op-app-header--user-menu-button:hover {
  background: var(--control-transparent-bgColor-hover, rgba(0, 0, 0, 0.04));
}

/* ===== 主体（复刻 OP .op-body → #main） ===== */
.op-body {
  flex: 1;
  display: flex;
  overflow: hidden;
  position: relative;
}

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
  overflow-x: hidden; /* OP: +allow-vertical-scrolling */
  overflow-y: auto;
  height: calc(100dvh - var(--header-height, 55px));
  position: relative;
  padding: 0 var(--main-menu-x-spacing, 12px) var(--main-menu-x-spacing, 12px) var(--main-menu-x-spacing, 12px);
}

/* 顶部容器（复刻 OP .main-menu--top-container） */
.main-menu--top-container {
  position: sticky;
  top: 0;
  z-index: 1;
  background: var(--main-menu-bg-color, #fff);
  padding-top: 16px; /* aligns with Primer pt:3 */
}
.main-menu--top-left {
  display: flex;
  align-items: center;
  overflow: hidden;
}
.main-menu--top-right {
  display: flex;
  justify-content: flex-end;
}

/* 返回按钮 */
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

/* 项目列表页标题（对齐 OP .main-menu--top-left 标题位） */
.op-sidebar--title {
  flex: 1;
  min-width: 0;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
  color: var(--main-menu-font-color, #333);
  font-size: var(--main-menu-font-size, 14px);
  font-weight: var(--base-text-weight-bold, 600);
  font-family: var(--body-font-family, inherit);
  height: var(--main-menu-item-height, 36px);
  line-height: var(--main-menu-item-height, 36px);
  padding: 0 8px;
}

/* 项目选择器（复刻 OP .op-project-select--trigger-button） */
.op-sidebar--project-select { flex: 1; min-width: 0; }
.op-sidebar--project-trigger {
  display: flex;
  align-items: center;
  gap: 6px;
  padding: 6px 8px;
  border: 1px solid transparent;
  border-radius: var(--borderRadius-medium, 4px);
  background: transparent;
  color: var(--main-menu-font-color, #333);
  cursor: pointer;
  font-size: var(--main-menu-font-size, 14px);
  font-weight: var(--base-text-weight-bold, 600);
  font-family: var(--body-font-family, inherit);
  height: var(--main-menu-item-height, 36px);
  line-height: var(--main-menu-item-height, 36px);
  text-align: left;
  overflow: hidden;
  flex: 1;
  min-width: 0;
}
.op-sidebar--project-trigger:hover {
  background: var(--control-transparent-bgColor-hover, rgba(0, 0, 0, 0.04));
  border-color: var(--main-menu-hover-border-color, transparent);
}
.op-sidebar--project-trigger-label {
  flex: 1;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}
.op-sidebar--project-trigger-icon { font-size: 12px; flex-shrink: 0; }

/* 折叠按钮（复刻 OP MainMenuToggleComponent） */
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

/* 展开按钮（复刻 OP #menu-toggle--expand-button） */
.op-sidebar--expand {
  position: absolute;
  left: 11px;
  top: var(--main-menu-toggler-top-spacing, 18px);
  z-index: calc(var(--main-menu-toggler-z-index, 550) + 1);
  display: flex;
  align-items: center;
  justify-content: center;
  width: 32px;
  height: 32px;
  border: none;
  border-radius: var(--borderRadius-medium, 4px);
  background: var(--main-menu-bg-color, #fff);
  color: var(--main-menu-font-color, #333);
  cursor: pointer;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.15);
}
.op-sidebar--expand:hover {
  background: var(--control-transparent-bgColor-hover, rgba(0, 0, 0, 0.04));
}

.op-body--collapsed #main-menu { display: none; }
.op-body--collapsed .content-wrapper { margin-left: 0; }

.op-sidebar--project-identifier {
  color: var(--op-gray-3, #999);
  font-size: 12px;
  margin-right: 6px;
}
.op-sidebar--project-name { font-size: 13px; }

.content-wrapper {
  flex: 1;
  margin: 0;
  padding: 0;
  overflow-y: auto;
  overflow-x: hidden;
  background-color: var(--body-background, #fff);
  position: relative;
}
.content { padding: 20px; }
</style>