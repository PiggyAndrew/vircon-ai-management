<template>
  <el-drawer v-model="visible" :title="`#${wp?.id} ${wp?.subject}`" size="480px">
    <div v-if="wp" class="detail" v-loading="loading">
      <div class="row">
        <el-tag :color="statusColor" effect="dark" size="small">{{ statusName(wp.statusId) }}</el-tag>
        <el-tag size="small">{{ typeName(wp.typeId) }}</el-tag>
        <el-tag size="small" type="warning">{{ priorityName(wp.priorityId) }}</el-tag>
      </div>

      <p class="desc">{{ wp.description || '（无描述）' }}</p>

      <el-descriptions :column="1" border size="small">
        <el-descriptions-item label="负责人">
          <el-select v-model="assigneeId" size="small" @change="onAssign" style="width: 100%" :disabled="!perm.has('edit_work_packages')">
            <el-option v-for="m in members" :key="m.userId" :label="m.displayName" :value="m.userId" />
            <el-option label="（未指派）" :value="undefined" />
          </el-select>
        </el-descriptions-item>
        <el-descriptions-item label="状态流转">
          <el-select v-model="targetStatus" size="small" placeholder="选择目标状态" @change="onStatusChange" style="width: 100%" :disabled="!perm.has('change_work_package_status')">
            <el-option v-for="s in allowedStatuses" :key="s.id" :label="s.name" :value="s.id" />
          </el-select>
        </el-descriptions-item>
        <el-descriptions-item label="起止">{{ wp.startDate?.slice(0, 10) }} ~ {{ wp.dueDate?.slice(0, 10) }}</el-descriptions-item>
        <el-descriptions-item label="进度">
          <el-progress :percentage="wp.percentDone" />
        </el-descriptions-item>
        <el-descriptions-item label="工时">{{ wp.loggedHours ?? 0 }} / {{ wp.estimatedHours ?? '-' }} h</el-descriptions-item>
        <el-descriptions-item label="版本/类别">{{ versionName(wp.versionId) }} / {{ categoryName(wp.categoryId) }}</el-descriptions-item>
      </el-descriptions>

      <div v-if="perm.has('log_time')" class="section">
        <div class="section-title">记工时</div>
        <div class="time-form">
          <el-input-number v-model="hours" :min="0.5" :step="0.5" size="small" style="width: 110px" />
          <el-date-picker v-model="spentOn" type="date" value-format="YYYY-MM-DD" size="small" style="width: 140px" />
          <el-button size="small" type="primary" @click="onLogTime">记录</el-button>
        </div>
      </div>

      <div v-if="perm.has('add_work_package_comments') || perm.has('add_work_package_watchers')" class="section">
        <div class="section-title">评论 / 活动流</div>
        <el-input v-if="perm.has('add_work_package_comments')" v-model="comment" type="textarea" :rows="2" placeholder="写评论..." />
        <div v-if="perm.has('add_work_package_comments') || perm.has('add_work_package_watchers')" class="comment-actions">
          <el-button v-if="perm.has('add_work_package_comments')" size="small" type="primary" @click="onComment">发表评论</el-button>
          <el-button v-if="perm.has('add_work_package_watchers')" size="small" @click="onWatch">{{ isWatching ? '取消关注' : '关注' }}</el-button>
        </div>
      </div>

      <el-timeline class="activity">
        <el-timeline-item v-for="j in journals" :key="j.id" :timestamp="j.createdAt?.slice(0, 16).replace('T', ' ')" size="small">
          <b>{{ j.userDisplayName }}</b> {{ actionText(j) }}
        </el-timeline-item>
      </el-timeline>
    </div>
  </el-drawer>
</template>

<script setup lang="ts">
import { ref, computed, watch, onMounted } from 'vue'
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
const targetStatus = ref<number | undefined>(undefined)
const allowedStatuses = ref<any[]>([])
const hours = ref(4)
const spentOn = ref(new Date().toISOString().slice(0, 10))
const comment = ref('')
const currentUserId = computed(() => userStore.userId || '1')
const isWatching = ref(false)

const statusName = (id: number) => statuses.value.find((s) => s.id === id)?.name ?? ''
const statusColor = computed(() => statuses.value.find((s) => s.id === wp.value?.statusId)?.color ?? '#909399')
const typeName = (id: number) => types.value.find((t) => t.id === id)?.name ?? ''
const priorityName = (id: number) => priorities.value.find((p) => p.id === id)?.name ?? ''
const versionName = (id?: number) => versions.value.find((v) => v.id === id)?.name ?? ''
const categoryName = (id?: number) => categories.value.find((c) => c.id === id)?.name ?? ''

function actionText(j: any) {
  const map: Record<string, string> = { create: '创建了工作包', status: '变更了状态', assign: '变更了负责人', comment: '评论', time: '记了工时' }
  return map[j.action] || '更新'
}

async function load() {
  if (!props.workPackageId) return
  loading.value = true
  wp.value = await workPackageApi.getWorkPackage(props.workPackageId)
  // 加载当前用户在该项目的权限（项目级）
  await perm.loadForProject(wp.value.projectId, currentUserId.value)
  assigneeId.value = wp.value.assigneeId
  isWatching.value = wp.value.watchers.includes(currentUserId.value)
  allowedStatuses.value = statuses.value.filter((s) => workPackageApi.allowedNextStatuses(wp.value.statusId).includes(s.id))
  journals.value = buildJournals(wp.value)
  loading.value = false
}

function buildJournals(wp: any): any[] {
  const list: any[] = []
  list.push({ id: 1, userId: wp.authorId, userDisplayName: wp.authorName, action: 'create', createdAt: wp.createdAt })
  // 模拟一条状态/评论历史，后续可扩展
  return list
}

async function onAssign() {
  await workPackageApi.assignWorkPackage(wp.value.id, assigneeId.value!)
  await load()
}

async function onStatusChange() {
  try {
    await workPackageApi.changeWorkPackageStatus(wp.value.id, targetStatus.value!)
    targetStatus.value = undefined
    await load()
  } catch (e: any) {
    alert(e.message)
  }
}

async function onLogTime() {
  await workPackageApi.createTimeEntry({
    workPackageId: wp.value.id,
    projectId: wp.value.projectId,
    hours: hours.value,
    spentOn: spentOn.value
  }, currentUserId.value)
  await load()
}

async function onComment() {
  if (!comment.value.trim()) return
  await workPackageApi.updateWorkPackage(wp.value.id, { description: wp.value.description })
  journals.value = [{ id: Date.now(), userId: currentUserId.value, userDisplayName: userStore.displayName || '用户', action: 'comment', note: comment.value, createdAt: new Date().toISOString() }, ...journals.value]
  comment.value = ''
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
.detail .row { display: flex; gap: 6px; margin-bottom: 10px; }
.desc { color: #555; margin: 10px 0; }
.section { margin-top: 16px; }
.section-title { font-weight: 600; margin-bottom: 8px; }
.time-form { display: flex; gap: 8px; align-items: center; }
.comment-actions { margin-top: 6px; display: flex; gap: 8px; }
.activity { margin-top: 16px; }
</style>
