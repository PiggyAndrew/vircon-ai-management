<template>
  <div class="dashboard-view">
    <el-row :gutter="16" class="stat-row">
      <el-col :span="4" v-for="s in statCards" :key="s.label">
        <el-card shadow="hover" class="stat-card">
          <div class="stat-value" :style="{ color: s.color }">{{ s.value }}</div>
          <div class="stat-label">{{ s.label }}</div>
        </el-card>
      </el-col>
    </el-row>

    <el-card shadow="never" class="matrix-card">
      <template #header>
        <div class="card-header">
          <span class="card-title">团队 × 项目 矩阵看板</span>
          <span class="refresh-hint">实时刷新：{{ lastUpdated }}</span>
        </div>
      </template>

      <div class="legend">
        <span class="legend-item"><i class="dot dot-green"></i>绿：无逾期且完成率≥80%</span>
        <span class="legend-item"><i class="dot dot-yellow"></i>黄：逾期≤2 或 50-80%</span>
        <span class="legend-item"><i class="dot dot-red"></i>红：逾期&gt;2 或 &lt;50%</span>
      </div>

      <el-table :data="rows" border style="width: 100%" :loading="loading">
        <el-table-column label="团队" width="150" fixed>
          <template #default="{ row }">
            <span class="team-name">{{ row.teamName }}</span>
            <el-tag size="small" :type="row.kind === 'HK' ? 'info' : 'success'" class="kind-tag">{{ row.kind }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column v-for="p in projects" :key="p.projectId" min-width="190">
          <template #header>
            <div class="proj-head">
              <div class="proj-name">{{ p.name }}</div>
              <div class="proj-code">{{ p.code }} · {{ p.status }}</div>
            </div>
          </template>
          <template #default="{ row }">
            <div class="cell">
              <el-tag :type="tagType(cellFor(row, p.projectId).rating)" effect="dark" size="small" class="cell-rating">
                {{ ratingText(cellFor(row, p.projectId).rating) }}
              </el-tag>
              <div class="cell-stats">
                <span>任务 {{ cellFor(row, p.projectId).taskCount }}</span>
                <span>完成 {{ cellFor(row, p.projectId).doneCount }}</span>
                <span :class="{ 'overdue-text': cellFor(row, p.projectId).overdueCount > 0 }">
                  逾期 {{ cellFor(row, p.projectId).overdueCount }}
                </span>
              </div>
              <el-progress :percentage="cellFor(row, p.projectId).completionRate" :stroke-width="8" />
            </div>
          </template>
        </el-table-column>
      </el-table>
    </el-card>
  </div>
</template>

<script setup lang="ts">
import { computed, onMounted, onUnmounted, ref } from 'vue'
import { ElMessage } from 'element-plus'
import {
  createDashboardConnection,
  getOverview,
  type DashboardOverview,
  type DashboardRating,
  type MatrixCell,
  type TeamMatrixRow
} from '../api/dashboard'

const loading = ref(false)
const overview = ref<DashboardOverview | null>(null)
const lastUpdated = ref('—')
let subscription: { stop: () => void } | null = null

const rows = computed(() => overview.value?.matrix.rows ?? [])
const projects = computed(() => overview.value?.matrix.projects ?? [])

const ratingMeta: Record<DashboardRating, { text: string; type: 'success' | 'warning' | 'danger' }> = {
  Green: { text: '绿', type: 'success' },
  Yellow: { text: '黄', type: 'warning' },
  Red: { text: '红', type: 'danger' }
}

function tagType(rating: DashboardRating): 'success' | 'warning' | 'danger' {
  return ratingMeta[rating].type
}

function ratingText(rating: DashboardRating): string {
  return ratingMeta[rating].text
}

function cellFor(row: TeamMatrixRow, projectId: number): MatrixCell {
  return (
    row.cells.find((c) => c.projectId === projectId) ?? {
      projectId,
      taskCount: 0,
      doneCount: 0,
      completionRate: 0,
      overdueCount: 0,
      rating: 'Green'
    }
  )
}

const statCards = computed(() => {
  const s = overview.value?.summary
  return [
    { label: '任务总数', value: s?.totalTasks ?? 0, color: '#409eff' },
    { label: '进行中', value: s?.inProgress ?? 0, color: '#e6a23c' },
    { label: '已完成', value: s?.done ?? 0, color: '#67c23a' },
    { label: '本周完成', value: s?.doneThisWeek ?? 0, color: '#67c23a' },
    { label: '逾期', value: s?.overdue ?? 0, color: '#f56c6c' }
  ]
})

async function refresh() {
  loading.value = true
  try {
    overview.value = await getOverview()
    lastUpdated.value = new Date().toLocaleTimeString()
  } catch {
    ElMessage.error('看板数据加载失败')
  } finally {
    loading.value = false
  }
}

onMounted(() => {
  void refresh()
  subscription = createDashboardConnection(() => {
    void refresh()
  })
})

onUnmounted(() => {
  subscription?.stop()
})
</script>

<style scoped>
.dashboard-view {
  display: flex;
  flex-direction: column;
  gap: 16px;
}

.stat-card {
  text-align: center;
}

.stat-value {
  font-size: 28px;
  font-weight: 700;
}

.stat-label {
  margin-top: 6px;
  color: #909399;
  font-size: 13px;
}

.card-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
}

.card-title {
  font-weight: 600;
}

.refresh-hint {
  color: #909399;
  font-size: 12px;
}

.legend {
  display: flex;
  gap: 24px;
  margin-bottom: 12px;
  font-size: 12px;
  color: #606266;
}

.legend-item {
  display: inline-flex;
  align-items: center;
  gap: 4px;
}

.dot {
  display: inline-block;
  width: 10px;
  height: 10px;
  border-radius: 50%;
}

.dot-green {
  background-color: #67c23a;
}

.dot-yellow {
  background-color: #e6a23c;
}

.dot-red {
  background-color: #f56c6c;
}

.team-name {
  font-weight: 600;
}

.kind-tag {
  margin-left: 6px;
}

.proj-head {
  line-height: 1.3;
}

.proj-name {
  font-weight: 600;
}

.proj-code {
  font-size: 12px;
  color: #909399;
}

.cell {
  display: flex;
  flex-direction: column;
  gap: 6px;
}

.cell-rating {
  width: 30px;
}

.cell-stats {
  display: flex;
  gap: 12px;
  font-size: 12px;
  color: #606266;
}

.overdue-text {
  color: #f56c6c;
  font-weight: 600;
}
</style>