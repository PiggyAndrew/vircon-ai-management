<template>
  <div class="orders-view">
    <el-card shadow="never">
      <div class="toolbar">
        <el-form inline class="filters" @submit.prevent>
          <el-form-item label="项目">
            <el-select v-model="projectCode" clearable placeholder="全部项目" style="width: 240px" @change="refresh">
              <el-option v-for="p in projects" :key="p.code" :label="`${p.code} ${p.name}`" :value="p.code" />
            </el-select>
          </el-form-item>
          <el-form-item>
            <el-button @click="resetFilter">重置</el-button>
          </el-form-item>
        </el-form>
        <el-button type="primary" icon="Refresh" :loading="syncing" @click="onSync">立即同步</el-button>
      </div>
    </el-card>

    <el-card shadow="never">
      <template #header>
        <div class="card-header">
          <span class="card-title">订单与打款</span>
          <span v-if="lastSync" class="sync-at">上次同步：{{ fmtDateTime(lastSync) }}</span>
        </div>
      </template>
      <el-table :data="rows" border style="width: 100%" :loading="loading">
        <el-table-column prop="orderCode" label="订单号" width="150">
          <template #default="{ row }">
            <span class="mono">{{ row.orderCode }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="projectCode" label="项目编码" width="120">
          <template #default="{ row }">
            <span class="mono">{{ row.projectCode }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="projectName" label="项目名称" min-width="160" show-overflow-tooltip />
        <el-table-column prop="phaseName" label="打款阶段" min-width="120" />
        <el-table-column label="金额" width="130" align="right">
          <template #default="{ row }">
            <span class="amount">¥{{ row.amount.toLocaleString() }}</span>
          </template>
        </el-table-column>
        <el-table-column label="支付状态" width="100">
          <template #default="{ row }">
            <el-tag :type="paymentTagType(row.paymentStatus)">{{ row.paymentStatus }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="截止日期" width="120">
          <template #default="{ row }">{{ fmtDate(row.dueDate) }}</template>
        </el-table-column>
      </el-table>
    </el-card>
  </div>
</template>

<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { ElMessage } from 'element-plus'
import { getOrders, syncOrders } from '../api/orders'
import type { OrderDto } from '../api/orders'
import { getProjects } from '../api/projects'
import { hasHttpResponse, errorMessage } from '../api/errors'

const loading = ref(false)
const syncing = ref(false)
const rows = ref<OrderDto[]>([])
const projects = ref<Awaited<ReturnType<typeof getProjects>>>([])
const projectCode = ref<string | undefined>(undefined)
const lastSync = ref<string>('')

function paymentTagType(status: string): 'success' | 'warning' | 'danger' {
  if (status === '已收') return 'success'
  if (status === '未收') return 'warning'
  return 'danger'
}

function fmtDate(iso: string | null): string {
  return iso ? iso.slice(0, 10) : '—'
}

function fmtDateTime(iso: string | null): string {
  return iso ? iso.replace('T', ' ').slice(0, 16) : '—'
}

function resetFilter() {
  projectCode.value = undefined
  void refresh()
}

async function refresh() {
  loading.value = true
  try {
    rows.value = await getOrders(projectCode.value)
    if (rows.value.length) lastSync.value = rows.value[0].syncedAt
  } catch (err) {
    if (!hasHttpResponse(err)) ElMessage.error(errorMessage(err, '订单列表加载失败'))
  } finally {
    loading.value = false
  }
}

async function onSync() {
  syncing.value = true
  try {
    const result = await syncOrders()
    lastSync.value = result.syncedAt
    ElMessage.success(`同步完成：新增 ${result.inserted}、更新 ${result.updated}、未匹配 ${result.unmatched}`)
    await refresh()
  } catch (err) {
    if (!hasHttpResponse(err)) ElMessage.error(errorMessage(err, '同步失败'))
  } finally {
    syncing.value = false
  }
}

onMounted(async () => {
  const projectRows = await getProjects().catch(() => [])
  projects.value = projectRows
  void refresh()
})
</script>

<style scoped>
.orders-view {
  display: flex;
  flex-direction: column;
  gap: 16px;
}

.toolbar {
  display: flex;
  align-items: center;
  justify-content: space-between;
  flex-wrap: wrap;
  gap: 12px;
}

.filters {
  margin: 0;
}

.card-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
}

.card-title {
  font-size: 15px;
  font-weight: 600;
}

.sync-at {
  font-size: 12px;
  color: #909399;
}

.amount {
  font-weight: 600;
}

.mono {
  font-family: Consolas, Monaco, monospace;
}
</style>