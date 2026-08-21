<template>
  <el-drawer v-model="visible" size="640px" :with-header="false">
    <div v-if="wp" class="detail" v-loading="loading">
      <!-- 头部 -->
      <div class="head">
        <div class="head-title">
          <span class="wp-id">#{{ wp.id }}</span>
          <span class="subject">{{ wp.subject }}</span>
        </div>
        <div class="head-tags">
          <el-tag :color="statusColor" effect="dark" size="small">{{ statusName(wp.statusId) }}</el-tag>
          <el-tag size="small" effect="plain">{{ typeName(wp.typeId) }}</el-tag>
          <el-tag size="small" :style="{ color: priorityColor, borderColor: priorityColor, background: 'transparent' }">{{ priorityName(wp.priorityId) }}</el-tag>
        </div>
        <div class="close-btn" @click="visible = false">
          <el-icon><Close /></el-icon>
        </div>
      </div>

      <!-- 属性 + 活动 两栏（OpenProject split） -->
      <div class="split">
        <div class="attrs-col">
          <el-descriptions :column="1" size="small" border>
            <el-descriptions-item label="状态">
              <el-select v-model="targetStatus" size="small" placeholder="选择目标状态" @change="onStatusChange" :disabled="!perm.has('change_work_package_status')" style="width: 100%">
                <el-option v-for="s in allowedStatuses" :key="s.id" :label="s.name" :value="s.id" />
              </el-select>
            </el-descriptions-item>
            <el-descriptions-item label="负责人">
              <el-select v-model="assigneeId" size="small" style="width: 100%" :disabled="!perm.has('assign_work_packages')" @change="onAssign">
                <el-option v-for="m in members" :key="m.userId" :label="m.displayName" :value="m.userId" />
                <el-option label="（未指派）" :value="undefined" />
              </el-select>
            </el-descriptions-item>
            <el-descriptions-item label="责任人">
              <el-select v-model="responsibleId" size="small" style="width: 100%" :disabled="!perm.has('assign_work_packages')" @change="onResponsibleChange">
                <el-option v-for="m in members" :key="m.userId" :label="m.displayName" :value="m.userId" />
                <el-option label="（未指定）" :value="undefined" />
              </el-select>
            </el-descriptions-item>
            <el-descriptions-item label="优先级">
              <el-select v-model="priorityId" size="small" @change="onPriorityChange" style="width: 100%" :disabled="!perm.has('edit_work_packages')">
                <el-option v-for="p in priorities" :key="p.id" :label="p.name" :value="p.id" />
              </el-select>
            </el-descriptions-item>
            <el-descriptions-item label="开始/截止">
              <div class="dates">
                <el-date-picker v-model="startDate" type="date" value-format="YYYY-MM-DD" size="small" style="width: 140px" :disabled="!perm.has('edit_work_packages')" @change="onDatesChange" />
                <span>~</span>
                <el-date-picker v-model="dueDate" type="date" value-format="YYYY-MM-DD" size="small" style="width: 140px" :disabled="!perm.has('edit_work_packages')" @change="onDatesChange" />
              </div>
            </el-descriptions-item>
            <el-descriptions-item label="进度">
              <el-progress :percentage="wp.percentDone" :stroke-width="10" />
            </el-descriptions-item>
            <el-descriptions-item label="工时">
              <span class="hours">{{ wp.loggedHours ?? 0 }} / {{ wp.estimatedHours ?? '-' }} h</span>
            </el-descriptions-item>
            <el-descriptions-item label="版本/类别">
              <span class="dim">{{ versionName(wp.versionId) }} / {{ categoryName(wp.categoryId) }}</span>
            </el-descriptions-item>
            <el-descriptions-item label="创建人">
              <span class="dim">{{ wp.authorName }} · {{ wp.createdAt?.slice(0, 10) }}</span>
            </el-descriptions-item>
          </el-descriptions>

          <div v-if="wp.description" class="desc-block">
            <div class="block-title">描述</div>
            <div class="desc">{{ wp.description }}</div>
          </div>

          <!-- 记工时 -->
          <div v-if="perm.has('log_time')" class="block">
            <div class="block-title">记工时</div>
            <div class="time-form">
              <el-input-number v-model="hours" :min="0.5" :step="0.5" size="small" style="width: 110px" />
              <el-date-picker v-model="spentOn" type="date" value-format="YYYY-MM-DD" size="small" style="width: 140px" />
              <el-button size="small" type="primary" @click="onLogTime">记录</el-button>
            </div>
          </div>
        </div>

        <div class="activity-col">
          <div class="block-title">评论</div>
          <div v-if="perm.has('add_work_package_comments')" class="comment-box">
            <el-input v-model="comment" type="textarea" :rows="2" placeholder="写评论…" />
            <div class="comment-actions">
              <el-button size="small" type="primary" @click="onComment">发表评论</el-button>
              <el-button v-if="perm.has('add_work_package_watchers')" size="small" @click="onWatch">{{ isWatching ? '取消关注' : '关注' }}</el-button>
            </div>
          </div>

          <div class="block-title" style="margin-top: 14px">活动</div>
          <el-timeline class="activity">
            <el-timeline-item v-for="j in journals" :key="j.id" :timestamp="fmtTime(j.createdAt)" size="small">
              <b>{{ j.userDisplayName }}</b>
              <span class="dim"> {{ actionText(j) }}</span>
              <div v-if="j.note" class="journal-note">{{ j.note }}</div>
            </el-timeline-item>
          </el-timeline>
        </div>
      </div>
    </div>
  </el-drawer>
</template>

<script setup lang="ts">
import { ref, computed, watch, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import { workPackageApi, settingsApi } from '../../api'
import { useUserStore } from '../../stores/user'
import { usePermissionStore } from '../../stores/permission'

const props = defineProps<{ workPackageId: number | null }>()
const visible = defineModel<boolean>({ required: true })
const userStore = useUserStore()
const perm = usePermissionStore()

const wp = ref<any>(null)
const members = ref<any[]>([])
const types = ref<any[]>([])
const statuses = ref<any[]>([])
const priorities = ref<any[]>([])
const versions = ref<any[]>([])
const categories = ref<any[]>([])
const journals = ref<any[]>([])
const loading = ref(false)

const assigneeId = ref<string | undefined>(undefined)
const responsibleId = ref<string | undefined>(undefined)
const targetStatus = ref<number | undefined>(undefined)
const priorityId = ref<number | undefined>(undefined)
const startDate = ref<string | undefined>(undefined)
const dueDate = ref<string | undefined>(undefined)
const allowedStatuses = ref<any[]>([])
const hours = ref(4)
const spentOn = ref(new Date().toISOString().slice(0, 10))
const comment = ref('')
const currentUserId = computed(() => userStore.userId || '')
const isWatching = ref(false)

const statusName = (id: number) => statuses.value.find((s) => s.id === id)?.name ?? ''
const statusColor = computed(() => statuses.value.find((s) => s.id === wp.value?.statusId)?.color ?? '#909399')
const typeName = (id: number) => types.value.find((t) => t.id === id)?.name ?? ''
const priorityName = (id: number) => priorities.value.find((p) => p.id === id)?.name ?? ''
const priorityColor = computed(() => {
  const map: Record<number, string> = { 1: '#a8b0b8', 2: '#2e7d32', 3: '#ef9e56', 4: '#d01100' }
  return map[wp.value?.priorityId] ?? '#a8b0b8'
})
const versionName = (id?: number) => versions.value.find((v) => v.id === id)?.name ?? '-'
const categoryName = (id?: number) => categories.value.find((c) => c.id === id)?.name ?? '-'

function actionText(j: any) {
  const map: Record<string, string> = { create: '创建了工作包', status: '变更了状态', assign: '变更了负责人', priority: '变更了优先级', comment: '发表了评论', time: '记了工时', dates: '调整了日期' }
  return map[j.action] || '更新'
}

function fmtTime(s?: string) {
  return s?.slice(0, 16).replace('T', ' ') || ''
}

async function buildJournals(wp: any): Promise<any[]> {
  const list: any[] = [{ id: -1, userId: wp.authorId, userDisplayName: wp.authorName, action: 'create', createdAt: wp.createdAt }]
  const entries = await workPackageApi.listJournals(wp.id)
  list.push(...entries)
  return list
}

async function load() {
  if (!props.workPackageId) return
  loading.value = true
  try {
    wp.value = await workPackageApi.getWorkPackage(props.workPackageId)
    await perm.loadForProject(wp.value.projectId, currentUserId.value)
assigneeId.value = wp.value.assigneeId
  responsibleId.value = wp.value.responsibleId
  priorityId.value = wp.value.priorityId
    startDate.value = wp.value.startDate?.slice(0, 10)
    dueDate.value = wp.value.dueDate?.slice(0, 10)
    isWatching.value = wp.value.watchers.includes(currentUserId.value)
    allowedStatuses.value = statuses.value.filter((s) => workPackageApi.allowedNextStatuses(wp.value.id).includes(s.id))
    journals.value = await buildJournals(wp.value)
  } catch (e: any) {
    ElMessage.error(e.message)
  } finally {
    loading.value = false
  }
}

async function onAssign() {
  try {
    await workPackageApi.assignWorkPackage(wp.value.id, assigneeId.value!)
    await load()
  } catch (e: any) {
    ElMessage.error(e.message)
  }
}

async function onResponsibleChange() {
  try {
    await workPackageApi.setResponsible(wp.value.id, responsibleId.value!)
    await load()
  } catch (e: any) {
    ElMessage.error(e.message)
  }
}

async function onStatusChange() {
  try {
    await workPackageApi.changeWorkPackageStatus(wp.value.id, targetStatus.value!)
    targetStatus.value = undefined
    await load()
  } catch (e: any) {
    ElMessage.error(e.message)
  }
}

async function onPriorityChange() {
  await workPackageApi.updateWorkPackage(wp.value.id, { priorityId: priorityId.value })
  await load()
}

async function onDatesChange() {
  await workPackageApi.updateWorkPackage(wp.value.id, { startDate: startDate.value, dueDate: dueDate.value })
  await load()
}

async function onLogTime() {
  await workPackageApi.createTimeEntry({
    workPackageId: wp.value.id,
    projectId: wp.value.projectId,
    hours: hours.value,
    spentOn: spentOn.value
  }, currentUserId.value)
  ElMessage.success('工时已记录')
  await load()
}

async function onComment() {
  if (!comment.value.trim()) return
  try {
    await workPackageApi.addComment(wp.value.id, comment.value)
    comment.value = ''
    await load()
  } catch (e: any) {
    ElMessage.error(e.message)
  }
}

async function onWatch() {
  await workPackageApi.toggleWatcher(wp.value.id, currentUserId.value)
  isWatching.value = !isWatching.value
}

watch(visible, (v) => {
  if (v) load()
})
onMounted(async () => {
  const [ts, sts, prs, vers, cats, mems] = await Promise.all([
    settingsApi.listTypes(), settingsApi.listStatuses(), settingsApi.listPriorities(),
    settingsApi.listVersions(), settingsApi.listCategories(), workPackageApi.listMembers()
  ])
  types.value = ts; statuses.value = sts; priorities.value = prs; versions.value = vers; categories.value = cats; members.value = mems
})
</script>

<style scoped>
.detail { min-height: 100%; }
.head { display: flex; align-items: center; gap: 10px; border-bottom: 1px solid var(--op-border); padding-bottom: 12px; position: relative; }
.head-title { display: flex; align-items: baseline; gap: 8px; }
.wp-id { color: var(--op-gray-3); font-size: 15px; }
.subject { font-size: 18px; font-weight: 700; }
.head-tags { display: flex; gap: 6px; margin-left: auto; }
.close-btn { cursor: pointer; color: var(--op-gray-3); margin-left: 8px; }
.close-btn:hover { color: var(--op-gray-1); }
.split { display: flex; gap: 20px; margin-top: 16px; }
.attrs-col { flex: 1; min-width: 0; }
.activity-col { flex: 1.1; min-width: 0; }
.block { margin-top: 16px; }
.block-title { font-weight: 600; font-size: 13px; margin-bottom: 8px; }
.desc-block { margin-top: 16px; }
.desc { color: var(--op-gray-2); font-size: 13px; white-space: pre-wrap; }
.dates { display: flex; align-items: center; gap: 6px; }
.hours { font-size: 13px; }
.dim { color: var(--op-gray-3); font-size: 13px; }
.time-form { display: flex; gap: 8px; align-items: center; }
.comment-box { margin-bottom: 8px; }
.comment-actions { margin-top: 6px; display: flex; gap: 8px; }
.activity { margin-top: 8px; }
.journal-note { color: var(--op-gray-2); font-size: 13px; margin-top: 2px; white-space: pre-wrap; }
</style>