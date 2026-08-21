<template>
  <div class="roadmap">
    <el-empty v-if="versions.length === 0" description="该项目暂无版本" />
    <div v-for="v in versions" :key="v.id" class="version">
      <div class="version-header">
        <span class="vname">{{ v.name }}</span>
        <span class="vdate">{{ v.startDate?.slice(0, 10) }} ~ {{ v.dueDate?.slice(0, 10) }}</span>
        <span class="vcount">{{ wpByVersion(v.id).length }} 个工作包</span>
      </div>
      <el-progress :percentage="versionProgress(v.id)" :stroke-width="12" />
      <div class="wp-list">
        <div v-for="wp in wpByVersion(v.id)" :key="wp.id" class="wp-item" @click="$emit('open-detail', wp.id)">
          <el-tag size="small" :color="statusColor(wp.statusId)" effect="dark">{{ statusName(wp.statusId) }}</el-tag>
          <span class="subject">{{ wp.subject }}</span>
          <span class="pct">{{ wp.percentDone }}%</span>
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
const versionProgress = (vid: number) => {
  const list = wpByVersion(vid)
  if (!list.length) return 0
  return Math.round(list.reduce((s, w) => s + w.percentDone, 0) / list.length)
}

onMounted(async () => {
  versions.value = await settingsApi.listVersions(props.projectId)
  workPackages.value = await workPackageApi.listWorkPackages({ projectId: props.projectId })
  statuses.value = await settingsApi.listStatuses()
})
</script>

<style scoped>
.version { margin-bottom: 24px; }
.version-header { display: flex; align-items: center; gap: 12px; margin-bottom: 8px; }
.vname { font-weight: 600; }
.vdate, .vcount { color: #999; font-size: 12px; }
.wp-list { margin-top: 8px; display: flex; flex-direction: column; gap: 4px; }
.wp-item { display: flex; align-items: center; gap: 8px; padding: 4px 6px; cursor: pointer; border-radius: 4px; }
.wp-item:hover { background: #f5f7fa; }
.subject { flex: 1; }
.pct { color: #999; font-size: 12px; }
</style>
