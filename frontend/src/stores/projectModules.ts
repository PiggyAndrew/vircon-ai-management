import { defineStore } from 'pinia'
import { projectApi } from '../api'

/**
 * 当前项目的 enabledModules（权威来源）。
 * MainLayout 读此 store 渲染左侧菜单；ProjectSettingsView 保存后写此 store 触发刷新。
 * 对齐 OpenProject 的 enabled_modules 表 → 导航联动。
 */
export const useProjectModulesStore = defineStore('projectModules', {
  state: () => ({
    projectId: null as number | null,
    modules: [] as string[],
    loading: false
  }),
  actions: {
    async fetch(projectId: number) {
      if (this.projectId === projectId && this.modules.length > 0) return
      this.loading = true
      try {
        const p = await projectApi.getProject(projectId)
        this.projectId = projectId
        this.modules = p.enabledModules || []
      } catch {
        this.modules = []
      } finally {
        this.loading = false
      }
    },
    /** 保存后由 ProjectSettingsView 调用，立即更新本地 state + 重新拉取 */
    async refresh(projectId: number) {
      this.loading = true
      try {
        const p = await projectApi.getProject(projectId)
        this.projectId = projectId
        this.modules = p.enabledModules || []
      } catch {
        this.modules = []
      } finally {
        this.loading = false
      }
    },
    reset() {
      this.projectId = null
      this.modules = []
    }
  }
})
