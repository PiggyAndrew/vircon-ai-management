<template>
  <div class="reports-view">
    <el-card shadow="never">
      <template #header>
        <div class="card-header">
          <span class="card-title">月度报告</span>
          <el-date-picker
            v-model="month"
            type="month"
            value-format="YYYY-MM"
            :clearable="false"
            @change="load"
          />
        </div>
      </template>

      <el-row :gutter="16" class="stat-row">
        <el-col :span="4" v-for="s in statCards" :key="s.label">
          <el-card shadow="hover" class="stat-card">
            <div class="stat-value" :style="{ color: s.color }">{{ s.value }}</div>
            <div class="stat-label">{{ s.label }}</div>
          </el-card>
        </el-col>
      </el-row>

      <el-row :gutter="16" class="chart-row">
        <el-col :span="12">
          <div ref="barRef" class="chart" />
        </el-col>
        <el-col :span="12">
          <div ref="lineRef" class="chart" />
        </el-col>
      </el-row>

      <el-table :data="report?.byTeam ?? []" border :loading="loading" style="margin-top: 16px">
        <el-table-column prop="teamName" label="团队" />
        <el-table-column prop="completedTasks" label="完成任务" />
        <el-table-column prop="standardHours" label="标准工时" />
        <el-table-column prop="actualHours" label="实际工时" />
        <el-table-column prop="overdueCount" label="逾期任务">
          <template #default="{ row }">
            <span :class="row.overdueCount > 2 ? 'text-red' : ''">{{ row.overdueCount }}</span>
          </template>
        </el-table-column>
      </el-table>
    </el-card>
  </div>
</template>

<script setup lang="ts">
import { computed, nextTick, onMounted, onUnmounted, ref } from 'vue'
import * as echarts from 'echarts'
import { ElMessage } from 'element-plus'
import { getMonthlyReport, type MonthlyReport } from '../api/reports'

const month = ref(new Date().toISOString().slice(0, 7))
const report = ref<MonthlyReport | null>(null)
const loading = ref(false)

const barRef = ref<HTMLElement | null>(null)
const lineRef = ref<HTMLElement | null>(null)
let barChart: echarts.ECharts | null = null
let lineChart: echarts.ECharts | null = null

const statCards = computed(() => {
  const r = report.value
  return [
    { label: '任务总数', value: r?.totalTasks ?? 0, color: '#409eff' },
    { label: '完成任务', value: r?.completedTasks ?? 0, color: '#67c23a' },
    { label: '逾期任务', value: r?.overdueCount ?? 0, color: '#f56c6c' },
    { label: '标准工时', value: r?.standardHours ?? 0, color: '#909399' },
    { label: '实际工时', value: r?.actualHours ?? 0, color: '#e6a23c' }
  ]
})

function renderCharts() {
  if (!report.value) return

  if (barRef.value) {
    barChart ??= echarts.init(barRef.value)
    barChart.setOption({
      title: { text: '团队工时对比（标准 vs 实际）', textStyle: { fontSize: 13 } },
      tooltip: { trigger: 'axis' },
      legend: { data: ['标准工时', '实际工时'], top: 26 },
      grid: { left: 48, right: 20, top: 60, bottom: 30 },
      xAxis: { type: 'category', data: report.value.byTeam.map((t) => t.teamName) },
      yAxis: { type: 'value', name: '小时' },
      series: [
        {
          name: '标准工时',
          type: 'bar',
          data: report.value.byTeam.map((t) => t.standardHours),
          itemStyle: { color: '#409eff' }
        },
        {
          name: '实际工时',
          type: 'bar',
          data: report.value.byTeam.map((t) => t.actualHours),
          itemStyle: { color: '#e6a23c' }
        }
      ]
    })
  }

  if (lineRef.value) {
    lineChart ??= echarts.init(lineRef.value)
    lineChart.setOption({
      title: { text: '每日完成量', textStyle: { fontSize: 13 } },
      tooltip: { trigger: 'axis' },
      grid: { left: 40, right: 20, top: 40, bottom: 30 },
      xAxis: { type: 'category', data: report.value.dailyCompleted.map((d) => d.date.slice(5)) },
      yAxis: { type: 'value' },
      series: [
        {
          name: '完成量',
          type: 'line',
          smooth: true,
          data: report.value.dailyCompleted.map((d) => d.completed),
          areaStyle: { opacity: 0.15 }
        }
      ]
    })
  }
}

async function load() {
  loading.value = true
  try {
    const [y, m] = month.value.split('-').map(Number)
    report.value = await getMonthlyReport(y, m)
    await nextTick()
    renderCharts()
  } catch {
    ElMessage.error('月度报告加载失败')
  } finally {
    loading.value = false
  }
}

function onResize() {
  barChart?.resize()
  lineChart?.resize()
}

onMounted(() => {
  void load()
  window.addEventListener('resize', onResize)
})

onUnmounted(() => {
  window.removeEventListener('resize', onResize)
  barChart?.dispose()
  lineChart?.dispose()
})
</script>

<style scoped>
.card-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
}

.card-title {
  font-weight: 600;
}

.stat-card {
  text-align: center;
}

.stat-value {
  font-size: 26px;
  font-weight: 700;
}

.stat-label {
  margin-top: 6px;
  color: #909399;
  font-size: 13px;
}

.chart {
  width: 100%;
  height: 320px;
}

.text-red {
  color: #f56c6c;
  font-weight: 600;
}
</style>