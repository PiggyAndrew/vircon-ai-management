<template>
  <div class="gantt">
    <div class="toolbar">
      <span class="hint">甘特图（按日期排布，含父子层级）</span>
    </div>
    <div class="gantt-body">
      <div class="rows">
        <div v-for="wp in tree" :key="wp.id" class="row" :style="{ paddingLeft: (depth(wp) * 20) + 'px' }">
          <span class="subject">{{ wp.subject }}</span>
        </div>
      </div>
      <div class="timeline">
        <div class="day-labels">
          <span v-for="(d, i) in dayLabels" :key="i" class="day-label">{{ d }}</span>
        </div>
        <div class="day-grid">
          <div class="grid-col" v-for="(_, i) in dayLabels" :key="i" :style="{ width: dayWidth + 'px' }"></div>
        </div>
        <div class="bars-layer">
          <div v-for="wp in tree" :key="'b' + wp.id" class="bar-row">
            <div
              class="bar"
              :class="wp.typeId === 3 ? 'milestone' : ''"
              :style="barStyle(wp)"
              :title="wp.subject"
              @click="$emit('open-detail', wp.id)"
            >{{ wp.subject }}</div>
          </div>
        </div>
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
const dayWidth = 24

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
  // 平铺展示（用 depth 缩进表现层级），里程碑排在末端
  return [...workPackages.value].sort((a, b) => (a.typeId === 3 ? 1 : 0) - (b.typeId === 3 ? 1 : 0))
})

const depth = (wp: any) => depthMap.value[wp.id] ?? 0

const totalDays = computed(() => Math.max(1, Math.round((maxDate.value.getTime() - minDate.value.getTime()) / 86400000)))

const dayLabels = computed(() => {
  const labels: string[] = []
  for (let i = 0; i < totalDays.value; i++) {
    const d = new Date(minDate.value.getTime() + i * 86400000)
    labels.push(`${d.getMonth() + 1}/${d.getDate()}`)
  }
  return labels
})

function barStyle(wp: any): Record<string, string> {
  const start = wp.startDate ? new Date(wp.startDate) : minDate.value
  const end = wp.dueDate ? new Date(wp.dueDate) : start
  let left = Math.round((start.getTime() - minDate.value.getTime()) / 86400000) * dayWidth
  let width = Math.max(dayWidth, Math.round((end.getTime() - start.getTime()) / 86400000) * dayWidth + dayWidth)
  if (wp.typeId === 3) { // 里程碑
    width = dayWidth / 2
    left = Math.round((end.getTime() - minDate.value.getTime()) / 86400000) * dayWidth
  }
  return { left: left + 'px', width: width + 'px' }
}

onMounted(async () => {
  workPackages.value = await workPackageApi.listWorkPackages({ projectId: props.projectId })
  computeDepth(workPackages.value)
  const dates = workPackages.value.filter((w) => w.startDate || w.dueDate)
  if (dates.length) {
    const starts = dates.map((w) => (w.startDate ? new Date(w.startDate) : new Date(w.dueDate)))
    const ends = dates.map((w) => (w.dueDate ? new Date(w.dueDate) : new Date(w.startDate)))
    minDate.value = new Date(Math.min(...starts.map((d) => d.getTime())))
    maxDate.value = new Date(Math.max(...ends.map((d) => d.getTime())))
    // 前后留白
    minDate.value = new Date(minDate.value.getTime() - 3 * 86400000)
    maxDate.value = new Date(maxDate.value.getTime() + 5 * 86400000)
  }
})
</script>

<style scoped>
.gantt { overflow-x: auto; }
.hint { color: #999; font-size: 13px; }
.gantt-body { display: flex; margin-top: 10px; min-width: 700px; }
.rows { width: 220px; flex-shrink: 0; }
.row { height: 36px; display: flex; align-items: center; border-bottom: 1px solid #f0f0f0; }
.subject { font-size: 13px; white-space: nowrap; overflow: hidden; text-overflow: ellipsis; max-width: 200px; }
.timeline { position: relative; flex: 1; }
.day-labels { display: flex; }
.day-label { width: 24px; font-size: 10px; color: #999; text-align: center; }
.day-grid { display: flex; position: absolute; top: 18px; }
.grid-col { border-left: 1px solid #f0f0f0; height: 36px; }
.bars-layer { position: absolute; top: 18px; left: 0; }
.bar-row { height: 36px; position: relative; border-bottom: 1px solid #f0f0f0; }
.bar {
  position: absolute;
  top: 8px;
  height: 20px;
  background: #409eff;
  border-radius: 4px;
  color: #fff;
  font-size: 11px;
  line-height: 20px;
  padding: 0 6px;
  overflow: hidden;
  cursor: pointer;
  white-space: nowrap;
}
.bar.milestone { background: #e6a23c; width: 12px !important; }
</style>
