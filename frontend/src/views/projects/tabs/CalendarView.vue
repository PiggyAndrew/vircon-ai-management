<template>
  <div class="calendar">
    <div class="toolbar">
      <el-button-group>
        <el-button size="small" @click="month -= 1">上一月</el-button>
        <el-button size="small" @click="goToday">今天</el-button>
        <el-button size="small" @click="month += 1">下一月</el-button>
      </el-button-group>
      <span class="title">{{ year }} 年 {{ month + 1 }} 月</span>
      <span class="legend">
        <span class="lg-item"><span class="lg-dot milestone"></span>里程碑</span>
        <span class="lg-item"><span class="lg-dot"></span>工作包</span>
        <span class="lg-item"><span class="lg-dot today"></span>今天</span>
      </span>
    </div>
    <div class="grid">
      <div class="weekday" v-for="d in ['一', '二', '三', '四', '五', '六', '日']" :key="d">{{ d }}</div>
      <div
        v-for="(day, i) in days"
        :key="i"
        class="day"
        :class="{ empty: !day, weekend: day && isWeekend(day), today: isToday(day), 'has-items': day && wpOnDate(day).length }"
      >
        <template v-if="day">
          <div class="day-num">{{ day.getDate() }}</div>
          <div class="items">
            <div
              v-for="wp in wpOnDate(day)"
              :key="wp.id"
              class="item"
              :class="wp.typeId === 3 ? 'milestone' : ''"
              @click="$emit('open-detail', wp.id)"
            >{{ wp.subject }}</div>
          </div>
        </template>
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
const year = ref(new Date().getFullYear())
const month = ref(new Date().getMonth())

const days = computed(() => {
  const first = new Date(year.value, month.value, 1)
  const startOffset = (first.getDay() + 6) % 7
  const list: (Date | null)[] = []
  for (let i = 0; i < startOffset; i++) list.push(null)
  const lastDay = new Date(year.value, month.value + 1, 0).getDate()
  for (let d = 1; d <= lastDay; d++) list.push(new Date(year.value, month.value, d))
  return list
})

function isWeekend(day: Date) {
  const d = day.getDay()
  return d === 0 || d === 6
}

function isToday(day: Date | null) {
  if (!day) return false
  const t = new Date()
  return day.getFullYear() === t.getFullYear() && day.getMonth() === t.getMonth() && day.getDate() === t.getDate()
}

function goToday() {
  year.value = new Date().getFullYear()
  month.value = new Date().getMonth()
}

function wpOnDate(day: Date) {
  const ds = day.toISOString().slice(0, 10)
  return workPackages.value.filter((w) => {
    if (w.typeId === 3) return w.dueDate?.slice(0, 10) === ds
    return (w.startDate && w.startDate.slice(0, 10) <= ds && w.dueDate && ds <= w.dueDate.slice(0, 10))
  })
}

onMounted(async () => {
  workPackages.value = await workPackageApi.listWorkPackages({ projectId: props.projectId })
})
</script>

<style scoped>
.toolbar { display: flex; align-items: center; gap: 12px; margin-bottom: 10px; flex-wrap: wrap; }
.title { font-weight: 600; }
.legend { margin-left: auto; display: flex; gap: 12px; font-size: 12px; color: var(--op-gray-3); }
.lg-item { display: inline-flex; align-items: center; gap: 4px; }
.lg-dot { width: 9px; height: 9px; border-radius: 3px; background: var(--op-main-light); border: 1px solid var(--op-main); display: inline-block; }
.lg-dot.milestone { background: #fdf6ec; border-color: #e6a23c; }
.lg-dot.today { background: #ffffe1; border-color: var(--op-danger); }
.grid { display: grid; grid-template-columns: repeat(7, 1fr); gap: 4px; }
.weekday { text-align: center; font-size: 12px; color: var(--op-gray-3); padding: 4px 0; }
.day {
  min-height: 90px;
  border: 1px solid var(--op-border);
  border-radius: 4px;
  padding: 4px;
  background: #fff;
}
.day.empty { background: #fafafa; }
.day.weekend { background: #fafafa; }
.day.today { border-color: var(--op-main); box-shadow: inset 0 0 0 1px var(--op-main); }
.day.has-items { background: #fefefe; }
.day-num { font-size: 12px; color: var(--op-gray-2); }
.day.today .day-num { color: var(--op-danger); font-weight: 700; }
.items { margin-top: 4px; display: flex; flex-direction: column; gap: 2px; }
.item {
  font-size: 11px;
  background: var(--op-main-lighter);
  color: var(--op-main);
  padding: 1px 4px;
  border-radius: 3px;
  cursor: pointer;
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
}
.item:hover { background: var(--op-main-light); }
.item.milestone { background: #fdf6ec; color: #b88230; }
</style>