<template>
  <div class="projects-view">
    <el-row :gutter="16">
      <el-col v-for="s in statCards" :key="s.label" :span="8">
        <el-card shadow="hover">
          <div class="stat-value" :style="{ color: s.color }">{{ s.value }}</div>
          <div class="stat-label">{{ s.label }}</div>
        </el-card>
      </el-col>
    </el-row>

    <el-card shadow="never">
      <template #header>
        <div class="card-header">
          <span class="card-title">项目列表</span>
          <el-button type="primary" icon="Plus" @click="openCreate">新建项目</el-button>
        </div>
      </template>

      <el-table :data="rows" border style="width: 100%" :loading="loading">
        <el-table-column prop="code" label="项目编码" width="130" fixed>
          <template #default="{ row }">
            <span class="mono">{{ row.code }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="name" label="项目名称" min-width="180" show-overflow-tooltip />
        <el-table-column prop="clientName" label="甲方" min-width="140" show-overflow-tooltip />
        <el-table-column label="状态" width="90">
          <template #default="{ row }">
            <el-tag :type="projectStatusTagType(row.status)">{{ normalizeProjectStatus(row.status) }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="开始日期" width="110">
          <template #default="{ row }">{{ fmtDate(row.startDate) }}</template>
        </el-table-column>
        <el-table-column label="结束日期" width="110">
          <template #default="{ row }">{{ fmtDate(row.endDate) }}</template>
        </el-table-column>
        <el-table-column label="操作" width="140" fixed="right">
          <template #default="{ row }">
            <el-button link type="primary" @click="openDetail(row)">详情</el-button>
            <el-button link type="primary" @click="openEdit(row)">编辑</el-button>
          </template>
        </el-table-column>
      </el-table>
    </el-card>

    <el-dialog v-model="formVisible" :title="editingId === null ? '新建项目' : '编辑项目'" width="520px">
      <el-form ref="formRef" :model="form" :rules="rules" label-width="90px">
        <el-form-item label="项目编码" prop="code">
          <el-input v-model="form.code" placeholder="如 DEMO-004（与飞书订单关联键）" :disabled="editingId !== null" />
        </el-form-item>
        <el-form-item label="项目名称" prop="name">
          <el-input v-model="form.name" />
        </el-form-item>
        <el-form-item label="甲方名称" prop="clientName">
          <el-input v-model="form.clientName" />
        </el-form-item>
        <el-form-item label="状态" prop="status">
          <el-select v-model="form.status" style="width: 100%">
            <el-option v-for="s in PROJECT_STATUSES" :key="s" :label="s" :value="s" />
          </el-select>
        </el-form-item>
        <el-form-item label="开始日期" prop="startDate">
          <el-date-picker v-model="form.startDate" type="date" value-format="YYYY-MM-DD" placeholder="可选" style="width: 100%" />
        </el-form-item>
        <el-form-item label="结束日期" prop="endDate">
          <el-date-picker v-model="form.endDate" type="date" value-format="YYYY-MM-DD" placeholder="可选" style="width: 100%" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="formVisible = false">取消</el-button>
        <el-button type="primary" :loading="submitting" @click="submit">保存</el-button>
      </template>
    </el-dialog>

    <el-drawer v-model="drawerVisible" title="项目详情" size="420px">
      <el-descriptions v-if="current" :column="1" border>
        <el-descriptions-item label="项目编码">{{ current.code }}</el-descriptions-item>
        <el-descriptions-item label="项目名称">{{ current.name }}</el-descriptions-item>
        <el-descriptions-item label="甲方名称">{{ current.clientName }}</el-descriptions-item>
        <el-descriptions-item label="状态">
          <el-tag :type="projectStatusTagType(current.status)">{{ normalizeProjectStatus(current.status) }}</el-tag>
        </el-descriptions-item>
        <el-descriptions-item label="开始日期">{{ fmtDate(current.startDate) }}</el-descriptions-item>
        <el-descriptions-item label="结束日期">{{ fmtDate(current.endDate) }}</el-descriptions-item>
        <el-descriptions-item label="创建时间">{{ fmtDateTime(current.createdAt) }}</el-descriptions-item>
      </el-descriptions>
    </el-drawer>
  </div>
</template>

<script setup lang="ts">
import { computed, onMounted, reactive, ref } from 'vue'
import { ElMessage } from 'element-plus'
import type { FormInstance, FormRules } from 'element-plus'
import {
  getProjects,
  createProject,
  updateProject,
  PROJECT_STATUSES,
  normalizeProjectStatus,
  projectStatusTagType
} from '../api/projects'
import type { ProjectDto, ProjectStatus } from '../api/projects'
import { hasHttpResponse, errorMessage } from '../api/errors'

const loading = ref(false)
const rows = ref<ProjectDto[]>([])

const formVisible = ref(false)
const editingId = ref<number | null>(null)
const submitting = ref(false)
const formRef = ref<FormInstance>()
const form = reactive({
  code: '',
  name: '',
  clientName: '',
  status: '准备' as ProjectStatus,
  startDate: '',
  endDate: ''
})

const rules: FormRules = {
  code: [
    { required: true, message: '请输入项目编码', trigger: 'blur' },
    { pattern: /^[A-Za-z0-9-]+$/, message: '仅支持字母、数字与连字符', trigger: 'blur' }
  ],
  name: [{ required: true, message: '请输入项目名称', trigger: 'blur' }],
  clientName: [{ required: true, message: '请输入甲方名称', trigger: 'blur' }],
  endDate: [
    {
      validator: (_rule, value: string, callback) => {
        if (value && form.startDate && value < form.startDate) {
          callback(new Error('结束日期不能早于开始日期'))
        } else {
          callback()
        }
      },
      trigger: 'change'
    }
  ]
}

const drawerVisible = ref(false)
const currentId = ref<number | null>(null)
const current = computed(() => rows.value.find((p) => p.id === currentId.value) ?? null)

const statCards = computed(() => {
  const total = rows.value.length
  const inProgress = rows.value.filter((p) => ['建模', '碰撞'].includes(normalizeProjectStatus(p.status))).length
  const finished = rows.value.filter((p) => ['竣工', '交付'].includes(normalizeProjectStatus(p.status))).length
  return [
    { label: '项目总数', value: total, color: '#409eff' },
    { label: '进行中（建模/碰撞）', value: inProgress, color: '#e6a23c' },
    { label: '已竣工/交付', value: finished, color: '#67c23a' }
  ]
})

function fmtDate(iso: string | null): string {
  return iso ? iso.slice(0, 10) : '—'
}

function fmtDateTime(iso: string | null): string {
  return iso ? iso.replace('T', ' ').slice(0, 16) : '—'
}

async function refresh() {
  loading.value = true
  try {
    rows.value = await getProjects()
  } catch (err) {
    if (!hasHttpResponse(err)) ElMessage.error(errorMessage(err, '项目列表加载失败'))
  } finally {
    loading.value = false
  }
}

function openCreate() {
  editingId.value = null
  form.code = ''
  form.name = ''
  form.clientName = ''
  form.status = '准备'
  form.startDate = ''
  form.endDate = ''
  formVisible.value = true
}

function openEdit(row: ProjectDto) {
  editingId.value = row.id
  form.code = row.code
  form.name = row.name
  form.clientName = row.clientName
  form.status = normalizeProjectStatus(row.status)
  form.startDate = row.startDate ? row.startDate.slice(0, 10) : ''
  form.endDate = row.endDate ? row.endDate.slice(0, 10) : ''
  formVisible.value = true
}

function openDetail(row: ProjectDto) {
  currentId.value = row.id
  drawerVisible.value = true
}

async function submit() {
  try {
    await formRef.value?.validate()
  } catch {
    return
  }
  submitting.value = true
  try {
    const payload = {
      code: form.code,
      name: form.name,
      clientName: form.clientName,
      status: form.status,
      startDate: form.startDate || undefined,
      endDate: form.endDate || undefined
    }
    if (editingId.value === null) {
      await createProject(payload)
      ElMessage.success('项目创建成功')
    } else {
      await updateProject(editingId.value, payload)
      ElMessage.success('项目已更新')
    }
    formVisible.value = false
    await refresh()
  } catch (err) {
    if (!hasHttpResponse(err)) ElMessage.error(errorMessage(err, '保存失败'))
  } finally {
    submitting.value = false
  }
}

onMounted(() => {
  void refresh()
})
</script>

<style scoped>
.projects-view {
  display: flex;
  flex-direction: column;
  gap: 16px;
}

.stat-value {
  font-size: 26px;
  font-weight: 600;
}

.stat-label {
  font-size: 13px;
  color: #909399;
  margin-top: 4px;
}

.card-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
}

.card-title {
  font-size: 15px;
  font-weight: 600;
}

.mono {
  font-family: Consolas, Monaco, monospace;
}
</style>
