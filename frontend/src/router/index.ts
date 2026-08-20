import { createRouter, createWebHistory } from 'vue-router'
import { useUserStore } from '../stores/user'

export interface MenuItem {
  path: string
  title: string
  icon: string
  roles: string[]
}

export const menus: MenuItem[] = [
  { path: '/dashboard', title: '总览看板', icon: 'Odometer', roles: ['CompanyAdmin', 'HkManager', 'SzMember'] },
  { path: '/projects', title: '项目管理', icon: 'Folder', roles: ['CompanyAdmin', 'HkManager'] },
  { path: '/tasks', title: '任务派单', icon: 'List', roles: ['CompanyAdmin', 'HkManager', 'SzMember'] },
  { path: '/documents', title: '资料管理', icon: 'Document', roles: ['CompanyAdmin', 'HkManager', 'SzMember'] },
  { path: '/timesheets', title: '工时填报', icon: 'Clock', roles: ['CompanyAdmin', 'SzMember'] },
  { path: '/orders', title: '订单打款', icon: 'Money', roles: ['CompanyAdmin', 'HkManager'] },
  { path: '/reports', title: '月报', icon: 'DataAnalysis', roles: ['CompanyAdmin', 'HkManager'] },
  { path: '/portal', title: '甲方门户', icon: 'User', roles: ['ClientViewer'] }
]

/** 菜单 path（去首斜杠）→ 页面组件映射；未列出的菜单降级 PlaceholderView */
const viewMap = {
  dashboard: () => import('../views/DashboardView.vue'),
  reports: () => import('../views/ReportsView.vue'),
  projects: () => import('../views/ProjectsView.vue'),
  tasks: () => import('../views/TasksView.vue'),
  documents: () => import('../views/DocumentsView.vue'),
  timesheets: () => import('../views/TimesheetsView.vue'),
  orders: () => import('../views/OrdersView.vue'),
  portal: () => import('../views/PortalView.vue')
}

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
      { path: '', redirect: '/dashboard' },
      ...menus.map((m) => {
        const key = m.path.replace('/', '') as keyof typeof viewMap
        return {
          path: m.path.replace('/', ''),
          name: m.path.replace('/', ''),
          component: viewMap[key] ?? (() => import('../views/PlaceholderView.vue')),
          meta: { title: m.title, roles: m.roles }
        }
      })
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
    return store.role === 'ClientViewer' ? '/portal' : '/dashboard'
  }
  return true
})

export default router
