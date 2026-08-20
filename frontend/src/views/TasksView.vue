<template>
  <div class="tasks-view">
    <el-card shadow="never">
      <div class="toolbar">
        <el-form inline class="filters" @submit.prevent>
          <el-form-item label="项目">
            <el-select v-model="query.projectId" clearable placeholder="全部" style="width: 180px" @change="refresh">
              <el-option v-for="p in projects" :key="p.id" :label="`${p.code} ${p.name}`" :value="p.id" />
            </el-select>
          </el-form-item>
          <el-form-item label="执行人">
            <el-select v-model="query.assigneeId" clearable placeholder="全部" style="width: 160px" @change="refresh">
              <el-option v-for="m in assignableMembers" :key="m.userId" :label="m.displayName" :value="m.userId" />
            </el-select>
          </el-form-item>
          <el-form-item label="状态">
            <el-select v-model="query.status" clearable placeholder="全部" style="width: 130px" @change="refresh">
              <el-option v-for="(meta, name) in TASK_STATUS" :key="name" :label="meta.label" :value="meta.code" />
            </el-select>
          </el-form-item>
          <el-form-item>
            <el-button @click="resetQuery">重置</el-button>
          </el-form-item>
        </el-form>
        <div class="toolbar-right">
          <el-radio-group v-model="viewMode" size="small">
            <el-radio-button value="table">表格</el-radio-button>
            <el-radio-button value="card">任务卡</el-radio-button>
          </el-radio-group>
          <el-button v-if="canManage" type="primary" icon="Plus" @click="openCreate">新建任务</el-button>
        </div>
      </div>
    </el-card>

    <template v-if="viewMode === 'table'">
      <el-card shadow="never">
        <el-table :data="rows" border style="width: 100%" :loading="loading">
          <el-table-column label="任务" min-width="220">
            <template #default="{ row }">
              <div class="task-title">{{ row.title }}</div>
              <div v-if="row.description" class="task-desc">{{ row.description }}</div>
            </template>
          </el-table-column>
          <el-table-column label="项目" width="160">
            <template #default="{ row }">
              <div>{{ row.project.code }}</div>
              <div class="sub-text">{{ row.project.name }}</div>
            </template>
          </el-table-column>
          <el-table-column label="标准工时" width="90">
            <template #default="{ row }">{{ row.stdHours }}h</template>
          </el-table-column>
          <el-table-column label="执行人" width="110">
            <template #default="{ row }">
              <span v-if="row.assigneeName">{{ row.assigneeName }}</span>
              <el-tag v-else type="info" size="small">未指派</el-tag>
            </template>
          </el-table-column>
          <el-table-column label="齐备度(创建时)" width="120">
            <template #default="{ row }">
              <el-tooltip :content="`当时齐备度 ${row.readinessAtCreation ?? '—'}%`" placement="top">
                <span>{{ row.readinessAtCreation ?? '—' }}%</span>
              </el-tooltip>
            </template>
          </el-table-column>
          <el-table-column label="SLA" width="140">
            <template #default="{ row }">
              <span :class="['sla-text', { overdue: sla(row).overdue }]">{{ sla(row).text }}</span>
            </template>
          </el-table-column>
          <el-table-column label="状态" width="100">
            <template #default="{ row }">
              <el-tag :type="statusMeta(row).tagType">{{ statusMeta(row).label }}</el-tag>
            </template>
          </el-table-column>
          <el-table-column label="操作" width="220" fixed="right">
            <template #default="{ row }">
              <el-button v-if="canManage" link type="primary" @click="openAssign(row)">指派</el-button>
<el-dropdown v-if="transitionTargets(row).length" trigger="click" @command="(to: TaskStatusName) => onTransition(row, to)">
                <el-button link type="primary">
                  流转<el-icon><ArrowDown /></el-icon>
                </el-button>
                <template #dropdown>
                  <el-dropdown-menu>
                    <el-dropdown-item v-for="to in transitionTargets(row)" :key="to" :command="to">
                      → {{ TASK_STATUS[to].label }}
                    </el-dropdown-item>
                  </el-dropdown-menu>
                </template>
              </el-dropdown>
            </template>
          </el-table-column>
        </el-table>
      </el-card>
    </template>

    <el-card v-else shadow="never">
      <div v-loading="loading" class="card-grid">
        <div v-for="row in rows" :key="row.id" class="task-card" :class="{ 'is-overdue': sla(row).overdue }">
          <div class="card-head">
            <span class="task-title">{{ row.title }}</span>
            <el-tag :type="statusMeta(row).tagType" size="small">{{ statusMeta(row).label }}</el-tag>
          </div>
          <div class="card-project">{{ row.project.code }} · {{ row.project.name }}</div>
          <div class="card-row">
            <span class="label">执行人</span>
            <span>{{ row.assigneeName ?? '未指派' }}</span>
          </div>
          <div class="card-row">
            <span class="label">齐备度(创建时)</span>
            <el-progress :percentage="row.readinessAtCreation ?? 0" :stroke-width="8" :show-text="false" class="readiness-bar" />
            <span class="mono">{{ row.readinessAtCreation ?? '—' }}%</span>
          </div>
          <div class="card-row">
            <span class="label">SLA</span>
            <span :class="['sla-text', { overdue: sla(row).overdue }]">{{ sla(row).text }}</span>
          </div>
          <div v-if="canManage" class="card-actions">
            <el-button size="small" type="primary" plain @click="openAssign(row)">指派</el-button>
            <el-dropdown v-if="transitionTargets(row).length" trigger="click" @command="(to: TaskStatusName) => onTransition(row, to)">
              <el-button size="small" type="primary" plain>
                流转<el-icon><ArrowDown /></el-icon>
              </el-button>
              <template #dropdown>
                <el-dropdown-menu>
                  <el-dropdown-item v-for="to in transitionTargets(row)" :key="to" :command="to">
                    → {{ TASK_STATUS[to].label }}
                  </el-dropdown-item>
                </el-dropdown-menu>
              </template>
            </el-dropdown>
          </div>
        </div>
        <el-empty v-if="!loading && rows.length === 0" description="暂无任务" />
      </div>
    </el-card>

    <el-dialog v-model="createVisible" title="新建任务" width="520px">
      <el-form ref="createFormRef" :model="createForm" :rules="createRules" label-width="90px">
        <el-form-item label="项目" prop="projectId">
          <el-select v-model="createForm.projectId" placeholder="选择项目" style="width: 100%">
            <el-option v-for="p in projects" :key="p.id" :label="`${p.code} ${p.name}`" :value="p.id" />
          </el-select>
        </el-form-item>
        <el-form-item label="任务标题" prop="title">
          <el-input v-model="createForm.title" placeholder="如：建筑模型初稿" />
        </el-form-item>
        <el-form-item label="描述" prop="description">
          <el-input v-model="createForm.description" type="textarea" :rows="2" placeholder="可选" />
        </el-form-item>
        <el-form-item label="标准工时" prop="stdHours">
          <el-input-number v-model="createForm.stdHours" :min="0.5" :step="0.5" style="width: 100%" />
        </el-form-item>
        <el-form-item label="SLA 截止" prop="slaDeadline">
          <el-date-picker
            v-model="createForm.slaDeadline"
            type="datetime"
            value-format="YYYY-MM-DDTHH:mm:ss"
            placeholder="选择截止时间"
            style="width: 100%"
          />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="createVisible = false">取消</el-button>
        <el-button type="primary" :loading="creating" @click="onCreate">创建</el-button>
      </template>
    </el-dialog>

    <el-dialog v-model="assignVisible" title="指派执行人" width="420px">
      <el-form label-width="90px">
        <el-form-item label="任务">
          <span>{{ assignTarget?.title }}</span>
        </el-form-item>
        <el-form-item label="执行人" required>
          <el-select v-model="assigneeId" placeholder="选择深圳团队执行人" style="width: 100%">
            <el-option v-for="m in assignableMembers" :key="m.userId" :label="m.displayName" :value="m.userId" />
          </el-select>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="assignVisible = false">取消</el-button>
        <el-button type="primary" :loading="assigning" @click="onAssign">确定</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { computed, onBeforeUnmount, onMounted, reactive, ref } from 'vue'
import { ElMessage } from 'element-plus'
import type { FormInstance, FormRules } from 'element-plus'
import {
  getTasks,
  createTask,
  assignTask,
  changeTaskStatus,
  TASK_STATUS,
  TASK_TRANSITIONS,
  resolveTaskStatus,
  slaInfo,
  canTransition
} from '../api/tasks'
import type { TaskCardDto, TaskStatusName } from '../api/tasks'
import { getProjects } from '../api/projects'
import { getMembers } from '../api/members'
import { hasHttpResponse, errorMessage } from '../api/errors'
import { useUserStore } from '../stores/user'

const store = useUserStore()
const canManage = computed(() => ['CompanyAdmin', 'HkManager'].includes(store.role))

const loading = ref(false)
const rows = ref<TaskCardDto[]>([])
const projects = ref<Awaited<ReturnType<typeof getProjects>>>([])
const assignableMembers = ref<Awaited<ReturnType<typeof getMembers>>>([])
const query = reactive<{ projectId?: number; assigneeId?: string; status?: number }>({})

const viewMode = ref<'table' | 'card'>('table')
const nowTick = ref(Date.now())
let timer: number | undefined

function statusMeta(row: TaskCardDto) {
  return TASK_STATUS[resolveTaskStatus(row)]
}

function sla(row: TaskCardDto) {
  return slaInfo(row.slaDeadline, nowTick.value)
}

function transitionTargets(row: TaskCardDto): TaskStatusName[] {
  const current = resolveTaskStatus(row)
  return TASK_TRANSITIONS[current].filter((to) => canTransition(current, to))
}

function resetQuery() {
  query.projectId = undefined
  query.assigneeId = undefined
  query.status = undefined
  void refresh()
}

async function refresh() {
  loading.value = true
  try {
    rows.value = await getTasks(query)
  } catch (err) {
    if (!hasHttpResponse(err)) ElMessage.error(errorMessage(err, '任务列表加载失败'))
  } finally {
    loading.value = false
  }
}

const createVisible = ref(false)
const creating = ref(false)
const createFormRef = ref<FormInstance>()
const createForm = reactive({
  projectId: undefined as number | undefined,
  title: '',
  description: '',
  stdHours: 8,
  slaDeadline: ''
})

const createRules: FormRules = {
  projectId: [{ required: true, message: '请选择项目', trigger: 'change' }],
  title: [{ required: true, message: '请输入任务标题', trigger: 'blur' }],
  stdHours: [{ required: true, message: '请输入标准工时', trigger: 'blur' }],
  slaDeadline: [{ required: true, message: '请选择 SLA 截止时间', trigger: 'change' }]
}

function openCreate() {
  createForm.projectId = undefined
  createForm.title = ''
  createForm.description = ''
  createForm.stdHours = 8
  createForm.slaDeadline = ''
  createVisible.value = true
}

async function onCreate() {
  try {
    await createFormRef.value?.validate()
  } catch {
    return
  }
  creating.value = true
  try {
    await createTask({
      projectId: createForm.projectId!,
      title: createForm.title,
      description: createForm.description || undefined,
      stdHours: createForm.stdHours,
      slaDeadline: createForm.slaDeadline
    })
    ElMessage.success('任务创建成功')
    createVisible.value = false
    await refresh()
  } catch (err) {
    // 409 齐备度不足：真实接口由 http 拦截器已弹错误体 message；mock 抛 Error 在此提示
    if (!hasHttpResponse(err)) ElMessage.error(errorMessage(err, '创建任务失败'))
  } finally {
    creating.value = false
  }
}

const assignVisible = ref(false)
const assigning = ref(false)
const assignTarget = ref<TaskCardDto | null>(null)
const assigneeId = ref('')

function openAssign(row: TaskCardDto) {
  assignTarget.value = row
  assigneeId.value = row.assignedToId ?? ''
  assignVisible.value = true
}

async function onAssign() {
  if (!assignTarget.value) return
  if (!assigneeId.value) {
    ElMessage.warning('请选择执行人')
    return
  }
  assigning.value = true
  try {
    await assignTask(assignTarget.value.id, assigneeId.value)
    ElMessage.success('指派成功')
    assignVisible.value = false
    await refresh()
  } catch (err) {
    if (!hasHttpResponse(err)) ElMessage.error(errorMessage(err, '指派失败'))
  } finally {
    assigning.value = false
  }
}

async function onTransition(row: TaskCardDto, to: TaskStatusName) {
  try {
    await changeTaskStatus(row.id, TASK_STATUS[to].code)
    ElMessage.success(`状态已流转为「${TASK_STATUS[to].label}」`)
    await refresh()
  } catch (err) {
    if (!hasHttpResponse(err)) ElMessage.error(errorMessage(err, '状态流转失败'))
  }
}

onMounted(async () => {
  timer = window.setInterval(() => {
    nowTick.value = Date.now()
  }, 60000)
  const [projectRows, memberRows] = await Promise.allSettled([getProjects(), getMembers('SzMember')])
  if (projectRows.status === 'fulfilled') projects.value = projectRows.value
  if (memberRows.status === 'fulfilled') assignableMembers.value = memberRows.value
  void refresh()
})

onBeforeUnmount(() => {
  if (timer) window.clearInterval(timer)
})
</script>

<style scoped>
.tasks-view {
  display: flex;
  flex-direction: column;
  gap: 16px;
}

.toolbar {
  display: flex;
  align-items: center;
  justify-content: space-between;
  flex-wrap: wrap;
  gap: 12px;
}

.filters {
  margin: 0;
}

.toolbar-right {
  display: flex;
  align-items: center;
  gap: 12px;
}

.task-title {
  font-weight: 500;
}

.task-desc {
  font-size: 12px;
  color: #909399;
  margin-top: 2px;
}

.sub-text {
  font-size: 12px;
  color: #909399;
}

.sla-text.overdue {
  color: #f56c6c;
  font-weight: 600;
}

.card-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(300px, 1fr));
  gap: 16px;
}

.task-card {
  border: 1px solid #ebeef5;
  border-radius: 8px;
  padding: 14px 16px;
  display: flex;
  flex-direction: column;
  gap: 8px;
  transition: box-shadow 0.2s;
}

.task-card:hover {
  box-shadow: 0 2px 12px rgba(0, 0, 0, 0.08);
}

.task-card.is-overdue {
  border-color: #f56c6c;
  background-color: #fef0f0;
}

.card-head {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 8px;
}

.card-project {
  font-size: 13px;
  color: #606266;
}

.card-row {
  display: flex;
  align-items: center;
  gap: 8px;
  font-size: 13px;
}

.card-row .label {
  color: #909399;
  width: 84px;
  flex-shrink: 0;
}

.readiness-bar {
  flex: 1;
}

.card-actions {
  display: flex;
  gap: 8px;
  margin-top: 4px;
}

.mono {
  font-family: Consolas, Monaco, monospace;
}
</style>