<template>
  <div class="project-detail" v-loading="loading">
    <el-page-header :content="project?.name" @back="goBack">
      <template #content>
        <div class="header">
          <span class="title">{{ project?.name }}</span>
          <el-tag :color="statusColor" effect="dark" size="small">{{ project?.statusId ? statusName(project.statusId) : '' }}</el-tag>
        </div>
      </template>
      <template #extra>
        <div class="meta">
          <span>标识：{{ project?.identifier }}</span>
          <span>甲方：{{ project?.clientName || '-' }}</span>
          <span v-if="project?.startDate">{{ project.startDate }} ~ {{ project.dueDate || '长期' }}</span>
        </div>
      </template>
    </el-page-header>

    <el-tabs v-model="activeTab" class="view-tabs" @tab-change="onTabChange">
      <el-tab-pane label="工作包" name="table">
        <WorkPackageTableView :project-id="projectId" @open-detail="openWpDetail" />
      </el-tab-pane>
      <el-tab-pane label="甘特图" name="gantt">
        <GanttView :project-id="projectId" />
      </el-tab-pane>
      <el-tab-pane label="看板" name="board">
        <BoardView :project-id="projectId" />
      </el-tab-pane>
      <el-tab-pane label="日历" name="calendar">
        <CalendarView :project-id="projectId" />
      </el-tab-pane>
      <el-tab-pane label="路线图" name="roadmap">
        <RoadmapView :project-id="projectId" />
      </el-tab-pane>
      <el-tab-pane label="时间追踪" name="time">
        <TimeView :project-id="projectId" />
      </el-tab-pane>
      <el-tab-pane label="Wiki" name="wiki">
        <WikiView :project-id="projectId" />
      </el-tab-pane>
      <el-tab-pane label="成员" name="members" lazy>
        <MembersView :project-id="projectId" />
      </el-tab-pane>
    </el-tabs>

    <WorkPackageDetailDrawer v-model="detailVisible" :work-package-id="currentWpId" />
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { projectApi, settingsApi } from '../../api'
import { useWorkspaceStore } from '../../stores/workspace'
import { useUserStore } from '../../stores/user'
import { usePermissionStore } from '../../stores/permission'
import WorkPackageTableView from './tabs/WorkPackageTableView.vue'
import GanttView from './tabs/GanttView.vue'
import BoardView from './tabs/BoardView.vue'
import CalendarView from './tabs/CalendarView.vue'
import RoadmapView from './tabs/RoadmapView.vue'
import TimeView from './tabs/TimeView.vue'
import WikiView from './tabs/WikiView.vue'
import MembersView from './tabs/MembersView.vue'
import WorkPackageDetailDrawer from '../workpackages/WorkPackageDetailDrawer.vue'

const route = useRoute()
const router = useRouter()
const ws = useWorkspaceStore()
const userStore = useUserStore()
const permStore = usePermissionStore()

const projectId = computed(() => Number(route.params.id))
const project = ref<any>(null)
const statusMap = ref<any[]>([])
const loading = ref(false)
const activeTab = ref(ws.currentProjectTab || 'table')
const detailVisible = ref(false)
const currentWpId = ref<number | null>(null)

const statusName = (id?: number) => statusMap.value.find((s) => s.id === id)?.name ?? ''
const statusColor = computed(() => statusMap.value.find((s) => s.id === project.value?.statusId)?.color ?? '')

async function load() {
  loading.value = true
  const [p, sts] = await Promise.all([projectApi.getProject(projectId.value), settingsApi.listProjectStatuses()])
  project.value = p
  statusMap.value = sts
  loading.value = false
  // 加载当前用户在该项目的权限快照（项目级权限）
  if (userStore.userId) await permStore.loadForProject(projectId.value, userStore.userId)
}

function onTabChange(name: string | number) {
  ws.setTab(String(name))
}

function openWpDetail(id: number) {
  currentWpId.value = id
  detailVisible.value = true
}

function goBack() {
  router.push('/projects')
}

onMounted(load)
</script>

<style scoped>
.header {
  display: flex;
  align-items: center;
  gap: 10px;
}
.title {
  font-size: 18px;
  font-weight: 600;
}
.meta {
  display: flex;
  gap: 16px;
  color: #666;
  font-size: 13px;
}
.view-tabs {
  margin-top: 12px;
}
</style>
