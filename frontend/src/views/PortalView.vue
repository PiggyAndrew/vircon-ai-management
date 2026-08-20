<template>
  <div class="portal-view">
    <el-alert
      type="info"
      :closable="false"
      show-icon
      title="甲方门户（只读）：以下为贵司项目的进度、里程碑与打款情况，数据实时同步，如需变更请联系我方项目经理。"
    />

    <div v-loading="loading" class="portal-list">
      <el-card v-for="p in cards" :key="p.project.id" shadow="never" class="portal-card">
        <template #header>
          <div class="card-header">
            <div>
              <span class="card-title">{{ p.project.name }}</span>
              <span class="card-code mono">{{ p.project.code }}</span>
              <el-tag :type="statusTagType(p.project.status)" size="small">{{ normalizeProjectStatus(p.project.status) }}</el-tag>
            </div>
            <span class="client-name">{{ p.project.clientName }}</span>
          </div>
        </template>

        <div class="section">
          <div class="section-title">资料齐备度</div>
          <el-progress :percentage="p.readiness?.readiness ?? 0" :stroke-width="12" :status="p.readiness?.gatePassed ? 'success' : undefined" />
        </div>

        <div class="section">
          <div class="section-title">
            项目进度
            <span class="section-sub">已完成 {{ p.doneCount }} / {{ p.tasks.length }} 项里程碑</span>
          </div>
          <el-progress :percentage="p.progressPercent" :stroke-width="12" :status="p.progressPercent === 100 ? 'success' : undefined" />
        </div>

        <div class="section">
          <div class="section-title">里程碑</div>
          <el-table :data="p.tasks" size="small" border>
            <el-table-column prop="title" label="里程碑" min-width="180" show-overflow-tooltip />
            <el-table-column label="状态" width="100">
              <template #default="{ row }">
                <el-tag :type="TASK_STATUS[resolveTaskStatus(row)].tagType" size="small">
                  {{ TASK_STATUS[resolveTaskStatus(row)].label }}
                </el-tag>
              </template>
            </el-table-column>
            <el-table-column label="SLA 截止" width="130">
              <template #default="{ row }">{{ fmtDate(row.slaDeadline) }}</template>
            </el-table-column>
          </el-table>
        </div>

        <div class="section">
          <div class="section-title">打款状态</div>
          <el-table :data="p.orders" size="small" border>
            <el-table-column prop="orderCode" label="订单号" width="140">
              <template #default="{ row }">
                <span class="mono">{{ row.orderCode }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="phaseName" label="打款阶段" min-width="120" />
            <el-table-column label="金额" width="120" align="right">
              <template #default="{ row }">¥{{ row.amount.toLocaleString() }}</template>
            </el-table-column>
            <el-table-column label="支付状态" width="100">
              <template #default="{ row }">
                <el-tag :type="paymentTagType(row.paymentStatus)" size="small">{{ row.paymentStatus }}</el-tag>
              </template>
            </el-table-column>
          </el-table>
        </div>
      </el-card>

      <el-empty v-if="!loading && cards.length === 0" description="暂无关联项目" />
    </div>
  </div>
</template>

<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { ElMessage } from 'element-plus'
import { getProjects, normalizeProjectStatus } from '../api/projects'
import type { ProjectDto } from '../api/projects'
import { getReadiness } from '../api/documents'
import type { ProjectReadiness } from '../api/documents'
import { getTasks, TASK_STATUS, resolveTaskStatus } from '../api/tasks'
import type { TaskCardDto } from '../api/tasks'
import { getOrders } from '../api/orders'
import type { OrderDto } from '../api/orders'
import { hasHttpResponse, errorMessage } from '../api/errors'

interface PortalCard {
  project: ProjectDto
  readiness: ProjectReadiness | null
  tasks: TaskCardDto[]
  orders: OrderDto[]
  doneCount: number
  progressPercent: number
}

const loading = ref(false)
const projects = ref<ProjectDto[]>([])
const details = ref<Record<number, PortalCard>>({})

const cards = computed(() => projects.value.map((p) => details.value[p.id]).filter((c): c is PortalCard => !!c))

function statusTagType(status: string | number): 'info' | 'primary' | 'warning' | 'success' {
  switch (normalizeProjectStatus(status)) {
    case '准备':
      return 'info'
    case '建模':
      return 'primary'
    case '碰撞':
      return 'warning'
    case '竣工':
    case '交付':
      return 'success'
  }
}

function paymentTagType(status: string): 'success' | 'warning' | 'danger' {
  if (status === '已收') return 'success'
  if (status === '未收') return 'warning'
  return 'danger'
}

function fmtDate(iso: string | null): string {
  return iso ? iso.slice(0, 10) : '—'
}

async function refresh() {
  loading.value = true
  try {
    projects.value = await getProjects()
    const results = await Promise.allSettled(
      projects.value.map(async (p) => {
        const [readiness, tasks, orders] = await Promise.allSettled([
          getReadiness(p.id),
          getTasks({ projectId: p.id }),
          getOrders(p.code)
        ])
        const taskRows = tasks.status === 'fulfilled' ? tasks.value : []
        const doneCount = taskRows.filter((t) => t.taskStatus === 3).length
        const progressPercent = taskRows.length ? Math.round((doneCount / taskRows.length) * 100) : 0
        return {
          project: p,
          readiness: readiness.status === 'fulfilled' ? readiness.value : null,
          tasks: taskRows,
          orders: orders.status === 'fulfilled' ? orders.value : [],
          doneCount,
          progressPercent
        } satisfies PortalCard
      })
    )
    const map: Record<number, PortalCard> = {}
    for (const r of results) {
      if (r.status === 'fulfilled') map[r.value.project.id] = r.value
    }
    details.value = map
  } catch (err) {
    if (!hasHttpResponse(err)) ElMessage.error(errorMessage(err, '门户数据加载失败'))
  } finally {
    loading.value = false
  }
}

onMounted(() => {
  void refresh()
})
</script>

<style scoped>
.portal-view {
  display: flex;
  flex-direction: column;
  gap: 16px;
}

.portal-list {
  display: flex;
  flex-direction: column;
  gap: 16px;
}

.portal-card {
  border-radius: 8px;
}

.card-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 12px;
}

.card-title {
  font-size: 15px;
  font-weight: 600;
  margin-right: 8px;
}

.card-code {
  font-size: 12px;
  color: #909399;
  margin-right: 8px;
}

.client-name {
  font-size: 13px;
  color: #909399;
}

.section {
  margin-bottom: 16px;
}

.section:last-child {
  margin-bottom: 0;
}

.section-title {
  font-size: 13px;
  font-weight: 600;
  color: #606266;
  margin-bottom: 8px;
}

.section-sub {
  font-size: 12px;
  color: #909399;
  font-weight: 400;
  margin-left: 8px;
}

.mono {
  font-family: Consolas, Monaco, monospace;
}
</style>