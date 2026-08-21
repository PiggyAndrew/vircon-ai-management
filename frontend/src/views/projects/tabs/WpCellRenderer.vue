<template>
  <div class="cell" :class="{ clickable: col.key === 'subject' }" @click.stop="onCellClick">
    <!-- 主题列：ID + 主题 -->
    <template v-if="col.key === 'subject'">
      <span class="wp-id">#{{ row.id }}</span>
      <span class="wp-subject" :class="{ overdue: isOverdue }">{{ row.subject }}</span>
      <el-tag v-if="isOverdue" type="danger" size="small" effect="dark" class="overdue-tag">逾期</el-tag>
    </template>

    <!-- 类型列 -->
    <el-tag v-else-if="col.key === 'typeId'" size="small" effect="plain">{{ typeName }}</el-tag>

    <!-- 状态列：行内快速流转 -->
    <el-select
      v-else-if="col.key === 'statusId'"
      :model-value="row.statusId"
      size="small"
      :disabled="!perm.has('change_work_package_status')"
      @change="(v: any) => onStatusChange(row, v)"
      @click.stop
    >
      <el-option v-for="s in nextStatuses(row)" :key="s.id" :label="s.name" :value="s.id" />
    </el-select>

    <!-- 优先级列：着色圆点 -->
    <span v-else-if="col.key === 'priorityId'" class="priority">
      <span class="pdot" :style="{ background: priorityColor }"></span>{{ priorityName }}
    </span>

    <!-- 负责人列：行内指派 -->
    <el-select
      v-else-if="col.key === 'assigneeId'"
      :model-value="row.assigneeId ?? ''"
      size="small"
      placeholder="未指派"
      clearable
      :disabled="!perm.has('assign_work_packages')"
      @change="(v: any) => onAssign(row, v)"
      @click.stop
    >
      <el-option v-for="m in members" :key="m.userId" :label="m.displayName" :value="m.userId" />
    </el-select>

    <!-- 日期列 -->
    <span v-else-if="col.key === 'startDate'" class="date">{{ row.startDate?.slice(0, 10) || '-' }}</span>
    <span v-else-if="col.key === 'dueDate'" class="date" :class="{ late: isOverdue }">{{ row.dueDate?.slice(0, 10) || '-' }}</span>

    <!-- 进度列 -->
    <el-progress v-else-if="col.key === 'percentDone'" :percentage="row.percentDone || 0" :stroke-width="8" />

    <!-- 工时列 -->
    <span v-else-if="col.key === 'hours'" class="hours">{{ row.loggedHours ?? 0 }} / {{ row.estimatedHours ?? '-' }}h</span>

    <!-- 版本 / 类别 -->
    <span v-else-if="col.key === 'versionId'" class="dim">{{ versionName }}</span>
    <span v-else-if="col.key === 'categoryId'" class="dim">{{ categoryName }}</span>

    <span v-else class="dim">{{ row[col.key] }}</span>
  </div>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import { ElMessage } from 'element-plus'
import { workPackageApi } from '../../../api'

const props = defineProps<{
  col: any
  row: any
  statuses: any[]
  types: any[]
  priorities: any[]
  versions: any[]
  members: any[]
  perm: any
}>()
const emit = defineEmits<{ (e: 'edit'): void }>()

const typeName = computed(() => props.types.find((t) => t.id === props.row.typeId)?.name ?? '')
const priorityName = computed(() => props.priorities.find((p) => p.id === props.row.priorityId)?.name ?? '')
const priorityColor = computed(() => {
  const map: Record<number, string> = { 1: '#a8b0b8', 2: '#2e7d32', 3: '#ef9e56', 4: '#d01100' }
  return map[props.row.priorityId] ?? '#a8b0b8'
})
const versionName = computed(() => props.versions.find((v) => v.id === props.row.versionId)?.name ?? '-')
const categoryName = computed(() => props.row.categoryId ? `C${props.row.categoryId}` : '-')

const isOverdue = computed(() => {
  const st = props.statuses.find((s) => s.id === props.row.statusId)
  return !st?.isClosed && props.row.dueDate && new Date(props.row.dueDate) < new Date()
})

function nextStatuses(row: any) {
  const current = row.statusId
  const next = workPackageApi.allowedNextStatuses(current)
  const list = props.statuses.filter((s) => next.includes(s.id))
  const currentStatus = props.statuses.find((s) => s.id === current)
  if (currentStatus) list.unshift(currentStatus)
  return list
}

async function onStatusChange(row: any, statusId: number) {
  if (statusId === row.statusId) return
  try {
    await workPackageApi.changeWorkPackageStatus(row.id, statusId)
    ElMessage.success(`已流转到「${props.statuses.find((s) => s.id === statusId)?.name}」`)
    emit('edit')
  } catch (e: any) {
    ElMessage.error(e.message)
  }
}

async function onAssign(row: any, userId: string | undefined) {
  try {
    await workPackageApi.assignWorkPackage(row.id, userId || '')
    ElMessage.success('负责人已更新')
    emit('edit')
  } catch (e: any) {
    ElMessage.error(e.message)
  }
}

function onCellClick() {
  if (props.col.key === 'subject') emit('edit')
}
</script>

<style scoped>
.cell { display: flex; align-items: center; gap: 6px; min-height: 24px; }
.wp-id { color: var(--op-gray-3); font-size: 12px; }
.wp-subject { color: var(--op-main); cursor: pointer; font-size: 13px; }
.wp-subject:hover { text-decoration: underline; }
.wp-subject.overdue { color: var(--op-danger); }
.overdue-tag { margin-left: 4px; }
.priority { display: inline-flex; align-items: center; gap: 5px; font-size: 13px; }
.pdot { width: 8px; height: 8px; border-radius: 50%; }
.date { font-size: 13px; color: var(--op-gray-2); }
.date.late { color: var(--op-danger); font-weight: 600; }
.hours { font-size: 13px; color: var(--op-gray-2); }
.dim { color: var(--op-gray-3); font-size: 13px; }
</style>