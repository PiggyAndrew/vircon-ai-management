<template>
  <div class="op-app">
    <!-- 顶栏：对齐 OpenProject op-topbar 结构 -->
    <header class="op-topbar">
      <!-- left：模块菜单 + Logo -->
      <ul class="op-app-menu op-app-menu--left">
        <li class="op-app-menu--item">
          <button class="op-app-menu--item-action" @click="router.push('/projects')" title="首页">
            <span class="op-logo--icon">港深</span>
          </button>
        </li>
        <li class="op-app-menu--item">
          <router-link to="/projects" class="op-app-menu--item-action" :class="{ 'selected': isGlobalActive('projects') }">
            <el-icon><Folder /></el-icon>
            <span>项目</span>
          </router-link>
        </li>
        <li v-if="store.role === 'CompanyAdmin'" class="op-app-menu--item">
          <router-link to="/settings" class="op-app-menu--item-action" :class="{ 'selected': isGlobalActive('settings') }">
            <el-icon><Setting /></el-icon>
            <span>管理</span>
          </router-link>
        </li>
      </ul>

      <!-- center：全局搜索（对齐 OpenProject .op-app-search） -->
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

      <!-- right：快速添加 + 通知 + 帮助 + 用户（对齐 OpenProject） -->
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
    <div class="op-body">
      <aside v-if="isInProject" class="op-sidebar">
        <!-- 项目切换器（对齐 OpenProject：项目选择在 sidebar 顶部） -->
        <div class="op-sidebar--project-select">
          <el-select
            :model-value="String(currentProjectId ?? '')"
            placeholder="选择项目"
            filterable
            clearable
            size="small"
            class="op-sidebar--project-switcher"
            @change="onProjectSwitch"
          >
            <el-option v-for="p in projectOptions" :key="p.id" :label="p.name" :value="String(p.id)">
              <span class="op-sidebar--project-identifier">{{ p.identifier }}</span>
              <span class="op-sidebar--project-name">{{ p.name }}</span>
            </el-option>
          </el-select>
        </div>
        <OpSidebar :groups="projectMenuGroups" :selected-key="activeProjectMenu" @select="onProjectMenuSelect" />
      </aside>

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
const isInProject = computed(() => route.params.id !== undefined)
const projectOptions = computed(() => projects.value.map((p) => ({ id: p.id, identifier: p.identifier, name: p.name })))

function isGlobalActive(key: string) {
  if (key === 'projects') return route.path.startsWith('/projects') && !isInProject.value
  if (key === 'settings') return route.path.startsWith('/settings')
  return false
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
/* ===== 整体布局（对齐 OpenProject base.html.erb） ===== */
.op-app { height: 100vh; display: flex; flex-direction: column; }

/* ===== 顶栏（对齐 OpenProject .op-topbar） ===== */
.op-topbar {
  height: 52px;
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 0 8px 0 0;
  background: var(--op-topbar-bg, #fff);
  border-bottom: 1px solid var(--op-border);
  flex-shrink: 0;
  z-index: 100;
}

/* 菜单列表（对齐 OpenProject .op-app-menu） */
.op-app-menu {
  display: flex;
  align-items: center;
  list-style: none;
  margin: 0;
  padding: 0;
  gap: 0;
}
.op-app-menu--left { padding-left: 8px; gap: 2px; }
.op-app-menu--right { padding-right: 8px; gap: 0; }

/* 菜单项（对齐 OpenProject .op-app-menu--item） */
.op-app-menu--item { margin: 0; }

/* 菜单链接/按钮（对齐 OpenProject .op-app-menu--item-action） */
.op-app-menu--item-action {
  display: flex;
  align-items: center;
  gap: 6px;
  padding: 6px 10px;
  border: 1px solid transparent;
  border-radius: var(--borderRadius-medium, 4px);
  background: transparent;
  color: var(--op-gray-2);
  text-decoration: none;
  font-size: 14px;
  cursor: pointer;
  transition: background .12s, color .12s;
  white-space: nowrap;
}
.op-app-menu--item-action:hover {
  background: var(--control-transparent-bgColor-hover, rgba(0,0,0,.04));
  color: var(--op-main);
}
.op-app-menu--item-action.selected {
  background: var(--op-main-light, #f0f5ff);
  color: var(--op-main-dark, #1a3a5c);
  font-weight: 600;
}

/* Logo 图标（对齐 OpenProject .op-logo--icon） */
.op-logo--icon {
  background: var(--op-main);
  color: #fff;
  font-size: 12px;
  font-weight: 700;
  padding: 4px 6px;
  border-radius: 4px;
  line-height: 1;
}

/* 搜索（对齐 OpenProject .op-app-search） */
.op-app-search {
  flex: 1;
  max-width: 480px;
  padding: 0 16px;
}
.op-app-search--input { width: 100%; }

/* 用户头像（对齐 OpenProject .op-top-menu-user-avatar） */
.op-top-menu-user-avatar { background: var(--op-main); color: #fff; }
.op-app-header--user-menu-button {
  padding: 2px;
  border: none;
  background: transparent;
  cursor: pointer;
  border-radius: 50%;
}
.op-app-header--user-menu-button:hover { background: var(--control-transparent-bgColor-hover, rgba(0,0,0,.04)); }

/* ===== 主体（对齐 OpenProject op-body → content-wrapper → content） ===== */
.op-body { flex: 1; display: flex; overflow: hidden; }
.op-sidebar {
  width: 220px;
  flex-shrink: 0;
  border-right: 1px solid var(--op-border);
  background: var(--op-bg-main, #fff);
  overflow-y: auto;
  display: flex;
  flex-direction: column;
}
.op-sidebar--project-select {
  padding: 12px 16px 8px;
  border-bottom: 1px solid var(--op-border);
}
.op-sidebar--project-switcher { width: 100%; }
.op-sidebar--project-identifier { color: var(--op-gray-3); font-size: 12px; margin-right: 6px; }
.op-sidebar--project-name { font-size: 13px; }
.content-wrapper { flex: 1; overflow-y: auto; }
.content { padding: 20px; }
</style>