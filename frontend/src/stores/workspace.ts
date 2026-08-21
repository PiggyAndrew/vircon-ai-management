import { defineStore } from 'pinia'

export const useWorkspaceStore = defineStore('workspace', {
  state: () => ({
    currentProjectId: null as number | null,
    currentProjectTab: 'table' as string // table | gantt | board | calendar | roadmap | time | wiki
  }),
  actions: {
    setProject(id: number | null) {
      this.currentProjectId = id
    },
    setTab(tab: string) {
      this.currentProjectTab = tab
    }
  }
})
