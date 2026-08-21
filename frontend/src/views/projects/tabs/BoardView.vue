<template>
  <div class="board">
    <div class="board-columns">
      <div v-for="s in statuses" :key="s.id" class="column" :class="{ closed: s.isClosed }">
        <div class="column-header">
          <span class="dot" :style="{ background: s.color }"></span>
          <span>{{ s.name }}</span>
          <span class="count">{{ cardsByStatus(s.id).length }}</span>
        </div>
        <div class="cards">
          <div
            v-for="c in cardsByStatus(s.id)"
            :key="c.id"
            class="card"
            :draggable="perm.has('change_work_package_status')"
            @dragstart="onDragStart($event, c)"
            @dragover.prevent
            @drop="onDrop($event, s.id)"
            @click="$emit('open-detail', c.id)"
          >
            <div class="card-subject">{{ c.subject }}</div>
            <div class="card-meta">
              <el-tag size="small" effect="plain">{{ typeName(c.typeId) }}</el-tag>
              <span class="assignee">{{ c.assigneeName || '-' }}</span>
            </div>
            <el-progress :percentage="c.percentDone" :stroke-width="6" v-if="c.percentDone > 0" />
          </div>
          <div v-if="cardsByStatus(s.id).length === 0" class="empty">暂无</div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { workPackageApi, settingsApi } from '../../../api'
import { usePermissionStore } from '../../../stores/permission'

const props = defineProps<{ projectId: number }>()
const emit = defineEmits<{ (e: 'open-detail', id: number): void }>()
const perm = usePermissionStore()

const cards = ref<any[]>([])
const statuses = ref<any[]>([])
const types = ref<any[]>([])
const dragging = ref<any>(null)

const typeName = (id: number) => types.value.find((t) => t.id === id)?.name ?? ''
const cardsByStatus = (statusId: number) => cards.value.filter((c) => c.statusId === statusId)

function onDragStart(e: DragEvent, c: any) {
  dragging.value = c
  if (e.dataTransfer) e.dataTransfer.effectAllowed = 'move'
}

async function onDrop(e: DragEvent, statusId: number) {
  e.preventDefault()
  if (!dragging.value) return
  const target = statuses.value.find((s) => s.id === statusId)
  if (!target || target.isClosed && dragging.value.statusId !== statusId) return
  if (dragging.value.statusId === statusId) return
  try {
    await workPackageApi.changeWorkPackageStatus(dragging.value.id, statusId)
    await load()
  } catch (err: any) {
    alert(err.message)
  }
  dragging.value = null
}

async function load() {
  cards.value = await workPackageApi.listWorkPackages({ projectId: props.projectId })
}

onMounted(async () => {
  statuses.value = await settingsApi.listStatuses()
  types.value = await settingsApi.listTypes()
  await load()
})
</script>

<style scoped>
.board { overflow-x: auto; }
.board-columns { display: flex; gap: 12px; min-width: 800px; }
.column {
  flex: 1;
  min-width: 180px;
  background: #f4f4f5;
  border-radius: 6px;
  padding: 8px;
  min-height: 300px;
}
.column-header {
  display: flex;
  align-items: center;
  gap: 6px;
  font-weight: 600;
  margin-bottom: 8px;
  padding: 0 4px;
}
.dot { width: 10px; height: 10px; border-radius: 50%; }
.count { color: #999; font-weight: 400; }
.cards { display: flex; flex-direction: column; gap: 8px; }
.card {
  background: #fff;
  border: 1px solid #ebeef5;
  border-radius: 6px;
  padding: 10px;
  cursor: pointer;
  box-shadow: 0 1px 2px rgba(0,0,0,.05);
}
.card:hover { border-color: #409eff; }
.card-subject { font-size: 13px; margin-bottom: 6px; }
.card-meta { display: flex; justify-content: space-between; align-items: center; margin-bottom: 4px; }
.assignee { font-size: 12px; color: #999; }
.empty { color: #bbb; text-align: center; padding: 20px 0; font-size: 12px; }
</style>
