<template>
  <div class="calendar">
    <div class="toolbar">
      <el-button-group>
        <el-button size="small" @click="month -= 1">上一月</el-button>
        <el-button size="small" @click="month = new Date().getMonth()">今天</el-button>
        <el-button size="small" @click="month += 1">下一月</el-button>
      </el-button-group>
      <span class="title">{{ year }} 年 {{ month + 1 }} 月</span>
    </div>
    <div class="grid">
      <div class="weekday" v-for="d in ['一','二','三','四','五','六','日']" :key="d">{{ d }}</div>
      <div
        v-for="(day, i) in days"
        :key="i"
        class="day"
        :class="{ empty: !day, today: isToday(day) }"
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
  const startOffset = (first.getDay() + 6) % 7 // 周一开始
  const list: (Date | null)[] = []
  for (let i = 0; i < startOffset; i++) list.push(null)
  const lastDay = new Date(year.value, month.value + 1, 0).getDate()
  for (let d = 1; d <= lastDay; d++) list.push(new Date(year.value, month.value, d))
  return list
})

function isToday(day: Date | null) {
  if (!day) return false
  const t = new Date()
  return day.getFullYear() === t.getFullYear() && day.getMonth() === t.getMonth() && day.getDate() === t.getDate()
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
.calendar { }
.toolbar { display: flex; align-items: center; gap: 12px; margin-bottom: 10px; }
.title { font-weight: 600; }
.grid { display: grid; grid-template-columns: repeat(7, 1fr); gap: 4px; }
.weekday { text-align: center; font-size: 12px; color: #999; padding: 4px 0; }
.day {
  min-height: 90px;
  border: 1px solid #ebeef5;
  border-radius: 4px;
  padding: 4px;
  background: #fff;
}
.day.empty { background: #fafafa; }
.day.today { border-color: #409eff; }
.day-num { font-size: 12px; color: #666; }
.items { margin-top: 4px; display: flex; flex-direction: column; gap: 2px; }
.item {
  font-size: 11px;
  background: #ecf5ff;
  color: #409eff;
  padding: 1px 4px;
  border-radius: 3px;
  cursor: pointer;
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
}
.item.milestone { background: #fdf6ec; color: #e6a23c; }
</style>
