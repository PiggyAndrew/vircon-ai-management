<template>
  <div class="board">
    <div class="board-columns">
      <div v-for="s in statuses" :key="s.id" class="column" :class="{ closed: s.isClosed }">
        <div class="column-header">
          <span class="dot" :style="{ background: s.color }"></span>
          <span>{{ s.name }}</span>
          <span class="count">{{ cardsByStatus(s.id).length }}</span>
          <el-dropdown v-if="perm.has('add_work_packages')" trigger="click" class="col-add" @command="(cmd: string) => onAddCard(s, cmd)">
            <el-icon class="add-icon"><Plus /></el-icon>
            <template #dropdown>
              <el-dropdown-menu>
                <el-dropdown-item command="new">新建卡片</el-dropdown-item>
                <el-dropdown-item command="existing">添加现有工作包</el-dropdown-item>
              </el-dropdown-menu>
            </template>
          </el-dropdown>
        </div>
        <div class="cards">
          <div
            v-for="c in cardsByStatus(s.id)"
            :key="c.id"
            class="card"
            :class="{ dragging: c.id === dragging?.id }"
            :draggable="perm.has('change_work_package_status')"
            @dragstart="onDragStart($event, c)"
            @dragover.prevent
            @drop="onDrop($event, s.id)"
            @click="$emit('open-detail', c.id)"
          >
            <div class="card-head">
              <span class="card-id">#{{ c.id }}</span>
              <span class="pdot" :style="{ background: priorityColor(c.priorityId) }"></span>
            </div>
            <div class="card-subject">{{ c.subject }}</div>
            <div class="card-meta">
              <el-tag size="small" effect="plain">{{ typeName(c.typeId) }}</el-tag>
              <span class="assignee"><el-icon><User /></el-icon>{{ c.assigneeName || '-' }}</span>
            </div>
            <div v-if="c.dueDate" class="card-due" :class="{ late: isLate(c) }">
              <el-icon><Clock /></el-icon>{{ c.dueDate.slice(0, 10) }}
            </div>
            <el-progress v-if="c.percentDone > 0" :percentage="c.percentDone" :stroke-width="5" />
          </div>
          <div v-if="cardsByStatus(s.id).length === 0" class="empty">暂无卡片</div>
        </div>
      </div>
    </div>

    <!-- 新建卡片对话框 -->
    <WorkPackageCreateDialog v-model="createVisible" :project-id="projectId" :parent-id="undefined" :types="types" :statuses="statuses" :priorities="priorities" :versions="projectVersions" :categories="projectCategories" :members="members" @created="load" />

    <!-- 添加现有工作包 -->
    <el-dialog v-model="existingVisible" title="添加现有工作包" width="480px">
      <el-select v-model="existingWpId" filterable placeholder="搜索工作包…" style="width: 100%">
        <el-option v-for="w in candidateExisting" :key="w.id" :label="`#${w.id} ${w.subject}`" :value="w.id" />
      </el-select>
      <template #footer>
        <el-button @click="existingVisible = false">取消</el-button>
        <el-button type="primary" @click="onAddExisting">添加</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import { workPackageApi, settingsApi } from '../../../api'
import { usePermissionStore } from '../../../stores/permission'
import WorkPackageCreateDialog from '../../workpackages/WorkPackageCreateDialog.vue'

const props = defineProps<{ projectId: number }>()
const emit = defineEmits<{ (e: 'open-detail', id: number): void }>()
const perm = usePermissionStore()

const cards = ref<any[]>([])
const statuses = ref<any[]>([])
const types = ref<any[]>([])
const priorities = ref<any[]>([])
const projectVersions = ref<any[]>([])
const projectCategories = ref<any[]>([])
const members = ref<any[]>([])
const dragging = ref<any>(null)

const createVisible = ref(false)
const existingVisible = ref(false)
const existingWpId = ref<number | undefined>(undefined)
const createTargetStatus = ref<number>(1)

const typeName = (id: number) => types.value.find((t) => t.id === id)?.name ?? ''
const cardsByStatus = (statusId: number) => cards.value.filter((c) => c.statusId === statusId)
const priorityColor = (id: number) => {
  const map: Record<number, string> = { 1: '#a8b0b8', 2: '#2e7d32', 3: '#ef9e56', 4: '#d01100' }
  return map[id] ?? '#a8b0b8'
}
const isLate = (c: any) => {
  const st = statuses.value.find((s) => s.id === c.statusId)
  return !st?.isClosed && new Date(c.dueDate) < new Date()
}

function onDragStart(e: DragEvent, c: any) {
  dragging.value = c
  if (e.dataTransfer) e.dataTransfer.effectAllowed = 'move'
}

async function onDrop(e: DragEvent, statusId: number) {
  e.preventDefault()
  if (!dragging.value) return
  const target = statuses.value.find((s) => s.id === statusId)
  if (!target) return
  if (target.isClosed && dragging.value.statusId !== statusId) return
  if (dragging.value.statusId === statusId) return
  try {
    await workPackageApi.changeWorkPackageStatus(dragging.value.id, statusId)
    ElMessage.success('已移动')
    await load()
  } catch (err: any) {
    ElMessage.error(err.message)
  }
  dragging.value = null
}

function onAddCard(status: any, cmd: string) {
  createTargetStatus.value = status.id
  if (cmd === 'new') {
    createVisible.value = true
  } else if (cmd === 'existing') {
    existingVisible.value = true
  }
}

const candidateExisting = ref<any[]>([])
async function onAddExisting() {
  if (!existingWpId.value) return
  const wp = cards.value.find((w) => w.id === existingWpId.value)
  if (!wp) return
  try {
    await workPackageApi.changeWorkPackageStatus(wp.id, createTargetStatus.value)
    ElMessage.success('已移动')
    existingVisible.value = false
    existingWpId.value = undefined
    await load()
  } catch (err: any) {
    ElMessage.error(err.message)
  }
}

async function load() {
  cards.value = await workPackageApi.listWorkPackages({ projectId: props.projectId })
  candidateExisting.value = cards.value.filter((w) => w.statusId !== createTargetStatus.value)
}

onMounted(async () => {
  statuses.value = await settingsApi.listStatuses()
  types.value = await settingsApi.listTypes()
  priorities.value = await settingsApi.listPriorities()
  projectVersions.value = await settingsApi.listVersions(props.projectId)
  projectCategories.value = await settingsApi.listCategories(props.projectId)
  members.value = await workPackageApi.listMembers()
  await load()
})
</script>

<style scoped>
.board { overflow-x: auto; }
.board-columns { display: flex; gap: 12px; min-width: 840px; }
.column {
  flex: 1;
  min-width: 190px;
  background: var(--op-bg-muted);
  border-radius: 6px;
  padding: 8px;
  min-height: 320px;
  border: 1px solid var(--op-border);
}
.column.closed { background: #fafafa; }
.column-header {
  display: flex;
  align-items: center;
  gap: 6px;
  font-weight: 600;
  margin-bottom: 8px;
  padding: 0 4px;
}
.dot { width: 10px; height: 10px; border-radius: 50%; }
.count { color: var(--op-gray-3); font-weight: 400; }
.col-add { margin-left: auto; }
.add-icon { color: var(--op-gray-3); cursor: pointer; }
.add-icon:hover { color: var(--op-main); }
.cards { display: flex; flex-direction: column; gap: 8px; }
.card {
  background: #fff;
  border: 1px solid var(--op-border);
  border-radius: 6px;
  padding: 10px;
  cursor: pointer;
  box-shadow: 0 1px 2px rgba(0, 0, 0, .05);
}
.card:hover { border-color: var(--op-main); }
.card.dragging { opacity: .5; }
.card-head { display: flex; justify-content: space-between; align-items: center; margin-bottom: 4px; }
.card-id { color: var(--op-gray-3); font-size: 12px; }
.pdot { width: 8px; height: 8px; border-radius: 50%; }
.card-subject { font-size: 13px; margin-bottom: 6px; font-weight: 500; }
.card-meta { display: flex; justify-content: space-between; align-items: center; margin-bottom: 4px; }
.assignee { display: inline-flex; align-items: center; gap: 3px; font-size: 12px; color: var(--op-gray-3); }
.card-due { display: flex; align-items: center; gap: 4px; font-size: 12px; color: var(--op-gray-3); margin-bottom: 4px; }
.card-due.late { color: var(--op-danger); font-weight: 600; }
.empty { color: var(--op-gray-4); text-align: center; padding: 20px 0; font-size: 12px; }
</style>