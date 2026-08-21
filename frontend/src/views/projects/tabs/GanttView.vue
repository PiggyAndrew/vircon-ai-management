<template>
  <div class="gantt">
    <div class="toolbar">
      <span class="hint">甘特图（按日期排布，含父子层级）</span>
      <div class="zoom-group">
        <el-button-group>
          <el-button size="small" @click="zoomOut">-</el-button>
          <el-button size="small" @click="zoomIn">+</el-button>
        </el-button-group>
        <span class="zoom-label">{{ dayWidth }}px/天</span>
      </div>
    </div>
    <div class="gantt-body" :style="{ width: ganttWidth + 'px' }">
      <div class="rows">
        <div v-for="wp in tree" :key="wp.id" class="row" :style="{ paddingLeft: (depth(wp) * 20) + 'px' }">
          <span class="subject">{{ wp.subject }}</span>
        </div>
      </div>
      <div class="timeline">
        <div class="day-labels">
          <span
            v-for="(d, i) in dayLabels"
            :key="i"
            class="day-label"
            :class="{ weekend: isWeekend(d.date), today: d.today }"
            :style="{ width: dayWidth + 'px' }"
          >{{ d.label }}</span>
        </div>
        <div class="grid-bars">
          <div v-for="wp in tree" :key="'g' + wp.id" class="bar-row" :style="{ paddingLeft: (depth(wp) * 20) + 'px', '--dw': dayWidth + 'px' }">
            <div
              class="bar"
              :class="wp.typeId === 3 ? 'milestone' : ''"
              :style="barStyle(wp)"
              :title="wp.subject"
              @click="$emit('open-detail', wp.id)"
            >
              <span class="bar-progress" :style="{ width: progressWidth(wp) + '%' }"></span>
              <span class="bar-text">{{ wp.subject }}</span>
            </div>
          </div>
        </div>
        <div class="today-line" :style="{ left: todayLeft + 'px' }"></div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { workPackageApi } from '../../../api'

const props = defineProps<{ projectId: number }>()
const emit = defineEmits<{ (e: 'open-detail', id: number): void }>()

const workPackages = ref<any[]>([])
const minDate = ref<Date>(new Date())
const maxDate = ref<Date>(new Date())
const dayWidth = ref(24)

const depthMap = ref<Record<number, number>>({})

function computeDepth(list: any[]) {
  const map: Record<number, number> = {}
  const findDepth = (wp: any, visited = new Set<number>()): number => {
    if (!wp.parentId) return 0
    if (visited.has(wp.id)) return 0
    visited.add(wp.id)
    const parent = list.find((p) => p.id === wp.parentId)
    return parent ? findDepth(parent, visited) + 1 : 0
  }
  list.forEach((wp) => (map[wp.id] = findDepth(wp)))
  depthMap.value = map
}

const tree = computed(() => {
  return [...workPackages.value].sort((a, b) => (a.typeId === 3 ? 1 : 0) - (b.typeId === 3 ? 1 : 0))
})

const depth = (wp: any) => depthMap.value[wp.id] ?? 0

const totalDays = computed(() => Math.max(1, Math.round((maxDate.value.getTime() - minDate.value.getTime()) / 86400000)))
const ganttWidth = computed(() => 220 + totalDays.value * dayWidth.value)

interface DayLabel { label: string; date: Date; today: boolean }

const dayLabels = computed<DayLabel[]>(() => {
  const labels: DayLabel[] = []
  const now = new Date()
  for (let i = 0; i < totalDays.value; i++) {
    const d = new Date(minDate.value.getTime() + i * 86400000)
    labels.push({ label: `${d.getMonth() + 1}/${d.getDate()}`, date: d, today: d.toDateString() === now.toDateString() })
  }
  return labels
})

function isWeekend(d: Date) {
  const day = d.getDay()
  return day === 0 || day === 6
}

function barStyle(wp: any): Record<string, string> {
  const start = wp.startDate ? new Date(wp.startDate) : minDate.value
  const end = wp.dueDate ? new Date(wp.dueDate) : start
  let left = Math.round((start.getTime() - minDate.value.getTime()) / 86400000) * dayWidth.value
  let width = Math.max(dayWidth.value, Math.round((end.getTime() - start.getTime()) / 86400000) * dayWidth.value + dayWidth.value)
  if (wp.typeId === 3) {
    width = dayWidth.value / 2
    left = Math.round((end.getTime() - minDate.value.getTime()) / 86400000) * dayWidth.value
  }
  return { left: left + 'px', width: width + 'px' }
}

function progressWidth(wp: any) {
  return Math.max(0, Math.min(100, wp.percentDone || 0))
}

const todayLeft = computed(() => {
  const now = new Date()
  const diff = Math.round((now.getTime() - minDate.value.getTime()) / 86400000)
  if (diff < 0 || diff > totalDays.value) return -100
  return diff * dayWidth.value
})

function zoomIn() { dayWidth.value = Math.min(40, dayWidth.value + 4) }
function zoomOut() { dayWidth.value = Math.max(12, dayWidth.value - 4) }

onMounted(async () => {
  workPackages.value = await workPackageApi.listWorkPackages({ projectId: props.projectId })
  computeDepth(workPackages.value)
  const dates = workPackages.value.filter((w) => w.startDate || w.dueDate)
  if (dates.length) {
    const starts = dates.map((w) => (w.startDate ? new Date(w.startDate) : new Date(w.dueDate)))
    const ends = dates.map((w) => (w.dueDate ? new Date(w.dueDate) : new Date(w.startDate)))
    minDate.value = new Date(Math.min(...starts.map((d) => d.getTime())))
    maxDate.value = new Date(Math.max(...ends.map((d) => d.getTime())))
    minDate.value = new Date(minDate.value.getTime() - 3 * 86400000)
    maxDate.value = new Date(maxDate.value.getTime() + 5 * 86400000)
  }
})
</script>

<style scoped>
.gantt { overflow-x: auto; }
.hint { color: var(--op-gray-3); font-size: 13px; }
.toolbar { display: flex; justify-content: space-between; align-items: center; margin-bottom: 10px; }
.zoom-group { display: flex; align-items: center; gap: 8px; }
.zoom-label { color: var(--op-gray-3); font-size: 12px; }
.gantt-body { display: flex; margin-top: 10px; }
.rows { width: 220px; flex-shrink: 0; }
.row { height: 36px; display: flex; align-items: center; border-bottom: 1px solid var(--op-gray-6); }
.subject { font-size: 13px; white-space: nowrap; overflow: hidden; text-overflow: ellipsis; max-width: 200px; }
.timeline { position: relative; flex: 1; min-width: 0; }
.day-labels { display: flex; }
.day-label {
  font-size: 10px; color: var(--op-gray-3); text-align: center;
  border-bottom: 1px solid var(--op-border); line-height: 18px; height: 18px;
  box-sizing: border-box; overflow: hidden; flex-shrink: 0;
}
.day-label.weekend { background: var(--op-gray-6); color: var(--op-gray-4); }
.day-label.today { background: #ffffe1; color: var(--op-main); font-weight: 700; }
.grid-bars { position: relative; }
.bar-row {
  height: 36px; position: relative; border-bottom: 1px solid var(--op-gray-6);
  background-image: repeating-linear-gradient(to right, transparent 0, transparent calc(var(--dw, 24px) - 1px), var(--op-gray-6) calc(var(--dw, 24px) - 1px), var(--op-gray-6) var(--dw, 24px));
}
.bar-row.weekend-row { background-color: rgba(243, 243, 243, .4); }
.bar {
  position: absolute;
  top: 8px;
  height: 20px;
  background: var(--op-main);
  border-radius: 4px;
  color: #fff;
  font-size: 11px;
  line-height: 20px;
  padding: 0 6px;
  overflow: hidden;
  cursor: pointer;
  white-space: nowrap;
  box-sizing: border-box;
}
.bar:hover { background: var(--op-main-dark); }
.bar-progress { position: absolute; left: 0; top: 0; height: 100%; background: var(--op-accent-dark); opacity: .85; }
.bar-text { position: relative; z-index: 1; padding-left: 4px; }
.bar.milestone { background: #e6a23c; width: 12px !important; border-radius: 50%; }
.bar.milestone .bar-progress { display: none; }
.bar.milestone .bar-text { display: none; }
.today-line {
  position: absolute;
  top: 18px;
  width: 2px;
  background: var(--op-danger);
  height: calc(100% - 18px);
  z-index: 5;
  pointer-events: none;
}
</style>