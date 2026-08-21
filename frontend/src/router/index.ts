import { createRouter, createWebHistory } from 'vue-router'
import { useUserStore } from '../stores/user'

export interface MenuItem {
  path: string
  title: string
  icon: string
  roles: string[]
}

export const menus: MenuItem[] = [
  { path: '/projects', title: '项目', icon: 'Folder', roles: ['CompanyAdmin', 'HkManager', 'SzMember', 'ClientViewer'] },
  { path: '/settings', title: '系统设置', icon: 'Setting', roles: ['CompanyAdmin'] }
]

const projectRoles = ['CompanyAdmin', 'HkManager', 'SzMember', 'ClientViewer']

const projectChildren = [
  { path: '', redirect: 'overview' },
  { path: 'overview', name: 'project-overview', component: () => import('../views/projects/tabs/OverviewView.vue'), meta: { title: '项目概览', roles: projectRoles } },
  { path: 'table', name: 'project-table', component: () => import('../views/projects/tabs/WorkPackageTableView.vue'), meta: { title: '工作包', roles: projectRoles } },
  { path: 'gantt', name: 'project-gantt', component: () => import('../views/projects/tabs/GanttView.vue'), meta: { title: '甘特图', roles: projectRoles } },
  { path: 'board', name: 'project-board', component: () => import('../views/projects/tabs/BoardView.vue'), meta: { title: '看板', roles: projectRoles } },
  { path: 'calendar', name: 'project-calendar', component: () => import('../views/projects/tabs/CalendarView.vue'), meta: { title: '日历', roles: projectRoles } },
  { path: 'roadmap', name: 'project-roadmap', component: () => import('../views/projects/tabs/RoadmapView.vue'), meta: { title: '路线图', roles: projectRoles } },
  { path: 'time', name: 'project-time', component: () => import('../views/projects/tabs/TimeView.vue'), meta: { title: '时间追踪', roles: projectRoles } },
  { path: 'wiki', name: 'project-wiki', component: () => import('../views/projects/tabs/WikiView.vue'), meta: { title: 'Wiki', roles: projectRoles } },
  { path: 'members', name: 'project-members', component: () => import('../views/projects/tabs/MembersView.vue'), meta: { title: '成员', roles: projectRoles } },
  { path: 'settings', name: 'project-settings', component: () => import('../views/projects/tabs/ProjectSettingsView.vue'), meta: { title: '项目设置', roles: ['CompanyAdmin', 'HkManager'] } }
]

const routes = [
  {
    path: '/login',
    name: 'login',
    component: () => import('../views/LoginView.vue'),
    meta: { public: true }
  },
  {
    path: '/',
    component: () => import('../layouts/MainLayout.vue'),
    children: [
      { path: '', redirect: '/projects' },
      { path: 'projects', name: 'projects', component: () => import('../views/projects/ProjectListView.vue'), meta: { title: '项目', roles: projectRoles } },
      {
        path: 'projects/:id',
        name: 'project-detail',
        component: () => import('../views/projects/ProjectDetailView.vue'),
        meta: { title: '项目详情', roles: projectRoles },
        children: projectChildren
      },
      { path: 'settings', name: 'settings', component: () => import('../views/settings/SettingsView.vue'), meta: { title: '系统设置', roles: ['CompanyAdmin'] } }
    ]
  },
  {
    path: '/:pathMatch(.*)*',
    redirect: '/'
  }
]

const router = createRouter({
  history: createWebHistory(),
  routes
})

router.beforeEach((to) => {
  const store = useUserStore()
  if (to.meta.public) return true
  if (!store.isLoggedIn) return { path: '/login', query: { redirect: to.fullPath } }

  const roles = (to.meta.roles as string[]) || []
  if (roles.length && !roles.includes(store.role)) {
    return '/projects'
  }
  return true
})

export default router