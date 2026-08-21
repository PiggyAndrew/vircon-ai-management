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
      { path: 'projects', name: 'projects', component: () => import('../views/projects/ProjectListView.vue'), meta: { title: '项目', roles: ['CompanyAdmin', 'HkManager', 'SzMember', 'ClientViewer'] } },
      { path: 'projects/:id', name: 'project-detail', component: () => import('../views/projects/ProjectDetailView.vue'), meta: { title: '项目详情', roles: ['CompanyAdmin', 'HkManager', 'SzMember', 'ClientViewer'] } },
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
