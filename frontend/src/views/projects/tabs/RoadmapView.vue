<template>
  <div class="roadmap">
    <el-empty v-if="versions.length === 0" description="该项目暂无版本" />
    <div v-for="v in versions" :key="v.id" class="version">
      <div class="version-header">
        <span class="vname">{{ v.name }}</span>
        <span class="vdate">{{ v.startDate?.slice(0, 10) }} ~ {{ v.dueDate?.slice(0, 10) }}</span>
        <span class="vcount">{{ wpByVersion(v.id).length }} 个工作包 · 已完成 {{ doneInVersion(v.id) }} 个</span>
      </div>
      <el-progress :percentage="versionProgress(v.id)" :stroke-width="12" :color="progressColor(versionProgress(v.id))" />
      <div class="wp-list">
        <div v-for="wp in wpByVersion(v.id)" :key="wp.id" class="wp-item" @click="$emit('open-detail', wp.id)">
          <span class="wp-id">#{{ wp.id }}</span>
          <el-tag size="small" :color="statusColor(wp.statusId)" effect="dark">{{ statusName(wp.statusId) }}</el-tag>
          <span class="subject">{{ wp.subject }}</span>
          <span class="assignee">{{ wp.assigneeName || '-' }}</span>
          <span class="pct">{{ wp.percentDone }}%</span>
          <el-progress :percentage="wp.percentDone" :stroke-width="6" class="row-progress" />
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { workPackageApi, settingsApi } from '../../../api'

const props = defineProps<{ projectId: number }>()
const emit = defineEmits<{ (e: 'open-detail', id: number): void }>()

const versions = ref<any[]>([])
const workPackages = ref<any[]>([])
const statuses = ref<any[]>([])

const statusName = (id: number) => statuses.value.find((s) => s.id === id)?.name ?? ''
const statusColor = (id: number) => statuses.value.find((s) => s.id === id)?.color ?? '#909399'
const wpByVersion = (vid: number) => workPackages.value.filter((w) => w.versionId === vid)
const doneInVersion = (vid: number) => wpByVersion(vid).filter((w) => statuses.value.find((s) => s.id === w.statusId)?.isClosed).length
const versionProgress = (vid: number) => {
  const list = wpByVersion(vid)
  if (!list.length) return 0
  return Math.round(list.reduce((s, w) => s + w.percentDone, 0) / list.length)
}
const progressColor = (p: number) => (p >= 100 ? 'var(--op-accent)' : p >= 50 ? 'var(--op-main)' : 'var(--op-warning)')

onMounted(async () => {
  versions.value = await settingsApi.listVersions(props.projectId)
  workPackages.value = await workPackageApi.listWorkPackages({ projectId: props.projectId })
  statuses.value = await settingsApi.listStatuses()
})
</script>

<style scoped>
.version { margin-bottom: 24px; }
.version-header { display: flex; align-items: center; gap: 12px; margin-bottom: 8px; flex-wrap: wrap; }
.vname { font-weight: 600; }
.vdate, .vcount { color: var(--op-gray-3); font-size: 12px; }
.wp-list { margin-top: 8px; display: flex; flex-direction: column; gap: 2px; }
.wp-item { display: flex; align-items: center; gap: 8px; padding: 5px 6px; cursor: pointer; border-radius: 4px; }
.wp-item:hover { background: var(--op-bg-muted); }
.wp-id { color: var(--op-gray-3); font-size: 12px; }
.subject { flex: 1; font-size: 13px; }
.assignee { color: var(--op-gray-3); font-size: 12px; width: 80px; }
.pct { color: var(--op-gray-3); font-size: 12px; width: 40px; text-align: right; }
.row-progress { width: 100px; }
</style>