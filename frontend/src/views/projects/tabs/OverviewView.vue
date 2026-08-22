<template>
  <div class="overview" v-loading="loading">
    <el-alert v-if="project?.isActive === false" type="warning" :closable="false" show-icon style="margin-bottom: 16px">
      该项目已归档（{{ project?.archivedAt?.slice(0,10) }}）。归档项目不显示在默认项目列表中。
      <template #extra>
        <el-button type="primary" size="small" @click="doActivate">激活项目</el-button>
      </template>
    </el-alert>
    <div class="ov-grid">
      <!-- 状态 / 描述组件 -->
      <el-card class="widget">
        <template #header><span class="wtitle">项目状态</span></template>
        <div class="status-row">
          <el-tag :color="statusColor" effect="dark" size="large">{{ statusName }}</el-tag>
          <span class="phase-tag">生命周期：{{ phaseName }}</span>
        </div>
        <p class="desc">{{ project?.description || '（暂无项目描述）' }}</p>
        <div class="kv">
          <div class="kv-item"><span class="k">甲方</span><span class="v">{{ project?.clientName || '-' }}</span></div>
          <div class="kv-item"><span class="k">标识</span><span class="v">{{ project?.identifier }}</span></div>
          <div class="kv-item"><span class="k">工期</span><span class="v">{{ project?.startDate }} ~ {{ project?.dueDate || '长期' }}</span></div>
        </div>
      </el-card>

      <!-- 进度组件 -->
      <el-card class="widget">
        <template #header><span class="wtitle">工作包进度</span></template>
        <div class="stat-grid">
          <div class="stat">
            <div class="stat-num">{{ wpStats.total }}</div>
            <div class="stat-label">全部</div>
          </div>
          <div class="stat">
            <div class="stat-num" style="color: var(--op-accent)">{{ wpStats.done }}</div>
            <div class="stat-label">已完成</div>
          </div>
          <div class="stat">
            <div class="stat-num" style="color: var(--op-flagged)">{{ wpStats.inProgress }}</div>
            <div class="stat-label">进行中</div>
          </div>
          <div class="stat">
            <div class="stat-num" style="color: var(--op-danger)">{{ wpStats.overdue }}</div>
            <div class="stat-label">已逾期</div>
          </div>
        </div>
        <el-progress :percentage="wpStats.avgDone" :stroke-width="10" style="margin-top: 12px" />
        <div class="progress-label">平均完成度 {{ wpStats.avgDone }}%</div>
      </el-card>

      <!-- 里程碑组件 -->
      <el-card class="widget" style="grid-column: span 2">
        <template #header>
          <div class="whead">
            <span class="wtitle">里程碑</span>
            <router-link :to="`/projects/${projectId}/roadmap`" class="more-link">路线图 →</router-link>
          </div>
        </template>
        <el-empty v-if="milestones.length === 0" description="暂无里程碑" :image-size="60" />
        <div v-else class="milestones">
          <div v-for="m in milestones" :key="m.id" class="ms-item" @click="$emit('open-detail', m.id)">
            <span class="ms-date">{{ m.dueDate?.slice(0, 10) }}</span>
            <el-tag :color="msStatusColor(m.statusId)" effect="dark" size="small">{{ msStatusName(m.statusId) }}</el-tag>
            <span class="ms-subject">{{ m.subject }}</span>
          </div>
        </div>
      </el-card>

      <!-- 成员组件 -->
      <el-card class="widget">
        <template #header>
          <div class="whead">
            <span class="wtitle">成员</span>
            <router-link :to="`/projects/${projectId}/members`" class="more-link">管理 →</router-link>
          </div>
        </template>
        <div class="member-list">
          <div v-for="m in members" :key="m.userId" class="member-row">
            <el-avatar :size="26" class="member-avatar">{{ m.userDisplayName?.slice(0, 1) }}</el-avatar>
            <span class="member-name">{{ m.userDisplayName }}</span>
            <el-tag v-for="rn in m.roleNames || []" :key="rn" size="small" effect="plain" style="margin-left: 4px">{{ rn }}</el-tag>
          </div>
        </div>
      </el-card>

      <!-- 版本组件 -->
      <el-card class="widget" style="grid-column: span 2">
        <template #header>
          <div class="whead">
            <span class="wtitle">版本</span>
            <router-link :to="`/projects/${projectId}/settings`" class="more-link">设置 →</router-link>
          </div>
        </template>
        <el-empty v-if="versions.length === 0" description="暂无版本" :image-size="60" />
        <div v-else class="version-list">
          <div v-for="v in versions" :key="v.id" class="version-row">
            <span class="version-name">{{ v.name }}</span>
            <el-tag v-if="v.status === 'locked'" type="warning" size="small">锁定</el-tag>
            <span class="version-date">{{ v.dueDate?.slice(0, 10) }}</span>
          </div>
        </div>
      </el-card>

      <!-- 近期工作包组件 -->
      <el-card class="widget" style="grid-column: span 2">
        <template #header>
          <div class="whead">
            <span class="wtitle">近期工作包</span>
            <router-link :to="`/projects/${projectId}/table`" class="more-link">工作包 →</router-link>
          </div>
        </template>
        <el-table :data="recent" size="small" @row-click="(row: any) => $emit('open-detail', row.id)">
          <el-table-column label="主题" prop="subject" min-width="200">
            <template #default="{ row }"><span class="subject-link">{{ row.subject }}</span></template>
          </el-table-column>
          <el-table-column label="状态" width="100">
            <template #default="{ row }">
              <el-tag :color="msStatusColor(row.statusId)" effect="dark" size="small">{{ msStatusName(row.statusId) }}</el-tag>
            </template>
          </el-table-column>
          <el-table-column label="负责人" width="90">
            <template #default="{ row }">{{ row.assigneeName || '-' }}</template>
          </el-table-column>
          <el-table-column label="截止" width="110">
            <template #default="{ row }">{{ row.dueDate?.slice(0, 10) }}</template>
          </el-table-column>
          <el-table-column label="进度" width="120">
            <template #default="{ row }">
              <el-progress :percentage="row.percentDone" :stroke-width="8" />
            </template>
          </el-table-column>
        </el-table>
      </el-card>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import { workPackageApi, settingsApi, projectApi, adminApi } from '../../../api'

const props = defineProps<{ projectId: number }>()
defineEmits<{ (e: 'open-detail', id: number): void }>()

const project = ref<any>(null)
const statusMap = ref<any[]>([])
const phaseMap = ref<any[]>([])
const types = ref<any[]>([])
const statuses = ref<any[]>([])
const workPackages = ref<any[]>([])
const members = ref<any[]>([])
const versions = ref<any[]>([])
const loading = ref(false)

const statusName = computed(() => statusMap.value.find((s) => s.id === project.value?.statusId)?.name ?? '')
const statusColor = computed(() => statusMap.value.find((s) => s.id === project.value?.statusId)?.color ?? '')
const phaseName = computed(() => phaseMap.value.find((p) => p.id === project.value?.lifecyclePhaseId)?.name ?? '')

const milestones = computed(() => workPackages.value.filter((w) => (types.value.find((t) => t.id === w.typeId)?.isMilestone) || w.typeId === 3))
const recent = computed(() => [...workPackages.value].sort((a, b) => (b.updatedAt || '').localeCompare(a.updatedAt || '')).slice(0, 6))

const wpStats = computed(() => {
  const total = workPackages.value.length
  const done = workPackages.value.filter((w) => statuses.value.find((s) => s.id === w.statusId)?.isClosed).length
  const inProgress = workPackages.value.filter((w) => !statuses.value.find((s) => s.id === w.statusId)?.isClosed).length
  const overdue = workPackages.value.filter((w) => {
    const st = statuses.value.find((s) => s.id === w.statusId)
    return !st?.isClosed && w.dueDate && new Date(w.dueDate) < new Date()
  }).length
  const avgDone = total ? Math.round(workPackages.value.reduce((s, w) => s + (w.percentDone || 0), 0) / total) : 0
  return { total, done, inProgress, overdue, avgDone }
})

const msStatusName = (id: number) => statuses.value.find((s) => s.id === id)?.name ?? ''
const msStatusColor = (id: number) => statuses.value.find((s) => s.id === id)?.color ?? '#909399'

onMounted(async () => {
  loading.value = true
  const [p, sts, phs, ts, wps, ms, vers] = await Promise.all([
    projectApi.getProject(props.projectId),
    settingsApi.listProjectStatuses(),
    settingsApi.listLifecyclePhases(),
    settingsApi.listTypes(),
    workPackageApi.listWorkPackages({ projectId: props.projectId }),
    adminApi.listProjectMembers(props.projectId),
    settingsApi.listVersions(props.projectId)
  ])
  project.value = p
  statusMap.value = sts
  phaseMap.value = phs
  types.value = ts
  statuses.value = await settingsApi.listStatuses()
  workPackages.value = wps
  members.value = ms
  versions.value = vers
  loading.value = false
})

async function doActivate() {
  try {
    await projectApi.activateProject(props.projectId)
    ElMessage.success('项目已激活')
    project.value = { ...project.value, isActive: true, archivedAt: null }
  } catch (e: any) { ElMessage.error(e.message) }
}
</script>

<style scoped>
.overview { min-height: 300px; }
.ov-grid { display: grid; grid-template-columns: repeat(2, 1fr); gap: 16px; }
.widget { }
.whead { display: flex; align-items: center; justify-content: space-between; }
.wtitle { font-weight: 600; font-size: 14px; }
.more-link { color: var(--op-main); font-size: 12px; text-decoration: none; }
.more-link:hover { text-decoration: underline; }
.status-row { display: flex; align-items: center; gap: 12px; margin-bottom: 12px; }
.phase-tag { color: var(--op-gray-3); font-size: 13px; }
.desc { color: var(--op-gray-2); font-size: 13px; margin: 8px 0 16px; }
.kv { display: flex; flex-direction: column; gap: 8px; }
.kv-item { display: flex; gap: 12px; font-size: 13px; }
.kv-item .k { color: var(--op-gray-3); width: 50px; flex-shrink: 0; }
.kv-item .v { color: var(--op-gray-1); }
.stat-grid { display: flex; justify-content: space-around; text-align: center; }
.stat-num { font-size: 26px; font-weight: 700; }
.stat-label { color: var(--op-gray-3); font-size: 12px; margin-top: 2px; }
.progress-label { color: var(--op-gray-3); font-size: 12px; margin-top: 6px; }
.milestones { display: flex; flex-direction: column; gap: 8px; }
.ms-item { display: flex; align-items: center; gap: 10px; padding: 6px 8px; border-radius: 4px; cursor: pointer; }
.ms-item:hover { background: var(--op-bg-muted); }
.ms-date { color: var(--op-gray-3); font-size: 12px; width: 90px; }
.ms-subject { font-size: 13px; }
.member-list { display: flex; flex-direction: column; gap: 8px; }
.member-row { display: flex; align-items: center; gap: 8px; }
.member-avatar { background: var(--op-main); color: #fff; flex-shrink: 0; }
.member-name { font-size: 13px; }
.subject-link { color: var(--op-main); cursor: pointer; }
.version-list { display: flex; flex-direction: column; gap: 8px; }
.version-row { display: flex; align-items: center; gap: 10px; padding: 6px 8px; border-radius: 4px; }
.version-row:hover { background: var(--op-bg-muted); }
.version-name { font-size: 13px; font-weight: 500; }
.version-date { color: var(--op-gray-3); font-size: 12px; margin-left: auto; }
</style>