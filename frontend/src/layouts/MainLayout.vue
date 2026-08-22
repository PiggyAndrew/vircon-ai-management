<template>
  <div class="op-app">
    <!-- 顶栏：对齐 OpenProject topbar 结构 -->
    <header class="op-topbar">
      <div class="topbar-left">
        <div class="brand" @click="router.push('/projects')">
          <span class="brand-logo">港深</span>
          <span class="brand-name">港深 BIM</span>
        </div>
        <nav class="global-nav">
          <router-link to="/projects" class="gitem" :class="{ active: isGlobalActive('projects') }">
            <el-icon><Folder /></el-icon><span>项目</span>
          </router-link>
          <router-link v-if="store.role === 'CompanyAdmin'" to="/settings" class="gitem" :class="{ active: isGlobalActive('settings') }">
            <el-icon><Setting /></el-icon><span>管理</span>
          </router-link>
        </nav>
      </div>

      <!-- center：全局搜索（对齐 OpenProject） -->
      <div class="topbar-center">
        <el-input
          v-model="searchText"
          placeholder="搜索工作包…"
          clearable
          size="small"
          class="global-search"
          @keyup.enter="onSearch"
        >
          <template #prefix><el-icon><Search /></el-icon></template>
        </el-input>
      </div>

      <div class="topbar-right">
        <!-- 项目切换器 -->
        <el-select
          v-if="projectOptions.length"
          :model-value="String(currentProjectId ?? '')"
          placeholder="选择项目"
          filterable
          clearable
          size="small"
          class="project-switcher"
          @change="onProjectSwitch"
        >
          <el-option v-for="p in projectOptions" :key="p.id" :label="p.name" :value="String(p.id)">
            <span class="opt-identifier">{{ p.identifier }}</span>
            <span class="opt-name">{{ p.name }}</span>
          </el-option>
        </el-select>
        <!-- 用户菜单 -->
        <el-dropdown trigger="click" @command="onUserCommand">
          <div class="user-chip">
            <el-avatar :size="28" class="user-avatar">{{ store.displayName?.slice(0, 1) }}</el-avatar>
            <span class="user-name">{{ store.displayName }}</span>
            <el-icon class="caret"><ArrowDown /></el-icon>
          </div>
          <template #dropdown>
            <el-dropdown-menu>
              <el-dropdown-item disabled>{{ roleName }}</el-dropdown-item>
              <el-dropdown-item divided command="logout">退出登录</el-dropdown-item>
            </el-dropdown-menu>
          </template>
        </el-dropdown>
      </div>
    </header>

    <!-- 主体：对齐 OpenProject op-body 结构 -->
    <div class="op-body">
      <aside v-if="isInProject" class="op-sidebar">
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
/* ===== 第一层：整体布局（对齐 OpenProject base.html.erb） ===== */
.op-app { height: 100vh; display: flex; flex-direction: column; }

/* 顶栏 */
.op-topbar {
  height: 52px;
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 0 16px;
  background: var(--op-topbar-bg, #fff);
  border-bottom: 1px solid var(--op-border);
  flex-shrink: 0;
  gap: 16px;
  z-index: 100;
}
.topbar-left { display: flex; align-items: center; gap: 24px; }
.brand { display: flex; align-items: center; gap: 8px; cursor: pointer; text-decoration: none; }
.brand-logo {
  background: var(--op-main);
  color: #fff;
  font-size: 13px;
  font-weight: 700;
  padding: 4px 8px;
  border-radius: 4px;
}
.brand-name { font-size: 16px; font-weight: 700; color: var(--op-main-dark); }
.global-nav { display: flex; gap: 4px; }
.gitem {
  display: flex;
  align-items: center;
  gap: 5px;
  padding: 6px 12px;
  border-radius: 4px;
  color: var(--op-gray-2);
  text-decoration: none;
  font-size: 14px;
}
.gitem:hover { background: var(--op-main-lighter); color: var(--op-main); }
.gitem.active { background: var(--op-main-light); color: var(--op-main-dark); font-weight: 600; }

/* center：全局搜索 */
.topbar-center { flex: 1; max-width: 480px; }
.global-search { width: 100%; }

/* right：项目切换 + 用户 */
.topbar-right { display: flex; align-items: center; gap: 12px; }
.project-switcher { width: 200px; }
.opt-identifier { color: var(--op-gray-3); font-size: 12px; margin-right: 8px; }
.opt-name { font-size: 13px; }
.user-chip { display: flex; align-items: center; gap: 8px; cursor: pointer; padding: 4px 8px; border-radius: 4px; }
.user-chip:hover { background: var(--op-main-lighter); }
.user-avatar { background: var(--op-main); color: #fff; }
.user-name { font-size: 14px; color: var(--op-gray-2); }
.caret { color: var(--op-gray-3); font-size: 12px; }

/* 主体：sidebar + content（对齐 OpenProject op-body → content-wrapper → content） */
.op-body { flex: 1; display: flex; overflow: hidden; }
.op-sidebar {
  width: 220px;
  flex-shrink: 0;
  border-right: 1px solid var(--op-border);
  background: var(--op-bg-main, #fff);
  overflow-y: auto;
}
.content-wrapper { flex: 1; overflow-y: auto; }
.content { padding: 20px; }
</style>