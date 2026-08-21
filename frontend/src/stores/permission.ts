import { defineStore } from 'pinia'
import { adminApi, permissionApi } from '../api'
import type { ProjectPermissionKey, ProjectPermissions } from '../api/types'

export const usePermissionStore = defineStore('permission', {
  state: () => ({
    current: null as ProjectPermissions | null,
    loading: false
  }),
  getters: {
    has: (state) => (key: ProjectPermissionKey) => !!state.current?.permissions.has(key),
    roleNames: (state) => state.current?.roleNames ?? []
  },
  actions: {
    // 加载当前用户在指定项目的权限快照（成员角色 → 项目角色 → 权限并集）
    async loadForProject(projectId: number, userId: string) {
      this.loading = true
      try {
        const [members, roles] = await Promise.all([
          adminApi.listProjectMembers(projectId),
          adminApi.listRoles()
        ])
        this.current = permissionApi.buildProjectPermissions(projectId, userId, members, roles)
      } finally {
        this.loading = false
      }
    },
    reset() {
      this.current = null
    }
  }
})