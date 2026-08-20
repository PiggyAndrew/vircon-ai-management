<template>
  <div class="timesheets-view">
    <el-row :gutter="16">
      <el-col :span="8">
        <el-card shadow="never">
          <template #header>
            <span class="card-title">填报工时</span>
          </template>
          <el-form :model="form" :rules="rules" ref="formRef" label-width="70px">
            <el-form-item label="日期" prop="workDate">
              <el-date-picker v-model="form.workDate" type="date" value-format="YYYY-MM-DD" style="width: 100%" />
            </el-form-item>
            <el-form-item label="项目" prop="projectId">
              <el-select v-model="form.projectId" placeholder="选择项目" style="width: 100%">
                <el-option v-for="p in projects" :key="p.id" :label="`${p.code} ${p.name}`" :value="p.id" />
              </el-select>
            </el-form-item>
            <el-form-item label="工时" prop="hours">
              <el-input-number v-model="form.hours" :min="0.5" :max="24" :step="0.5" style="width: 100%" />
            </el-form-item>
            <el-form-item label="说明" prop="note">
              <el-input v-model="form.note" type="textarea" :rows="2" placeholder="可选" />
            </el-form-item>
            <el-form-item>
              <el-button type="primary" :loading="submitting" style="width: 100%" @click="onSubmit">提交</el-button>
            </el-form-item>
          </el-form>
        </el-card>
      </el-col>

      <el-col :span="16">
        <el-card shadow="never">
          <template #header>
            <div class="card-header">
              <span class="card-title">{{ isSzMember ? '我的工时记录' : '工时记录' }}</span>
              <el-form inline class="filters" @submit.prevent>
                <el-form-item>
                  <el-date-picker
                    v-model="query.from"
                    type="date"
                    value-format="YYYY-MM-DD"
                    placeholder="开始日期"
                    @change="refresh"
                  />
                </el-form-item>
                <el-form-item>
                  <el-date-picker
                    v-model="query.to"
                    type="date"
                    value-format="YYYY-MM-DD"
                    placeholder="结束日期"
                    @change="refresh"
                  />
                </el-form-item>
                <el-form-item>
                  <el-button @click="resetQuery">重置</el-button>
                </el-form-item>
              </el-form>
            </div>
          </template>
          <el-table :data="rows" border style="width: 100%" :loading="loading">
            <el-table-column label="日期" width="120">
              <template #default="{ row }">{{ fmtDate(row.workDate) }}</template>
            </el-table-column>
            <el-table-column label="项目" min-width="180">
              <template #default="{ row }">
                <div>{{ row.projectCode }}</div>
                <div class="sub-text">{{ row.projectName }}</div>
              </template>
            </el-table-column>
            <el-table-column label="工时" width="80">
              <template #default="{ row }">{{ row.hours }}h</template>
            </el-table-column>
            <el-table-column label="填报人" width="110">
              <template #default="{ row }">{{ row.userDisplayName }}</template>
            </el-table-column>
            <el-table-column label="说明" min-width="140" show-overflow-tooltip>
              <template #default="{ row }">{{ row.note || '—' }}</template>
            </el-table-column>
          </el-table>
        </el-card>
      </el-col>
    </el-row>
  </div>
</template>

<script setup lang="ts">
import { computed, onMounted, reactive, ref } from 'vue'
import { ElMessage } from 'element-plus'
import type { FormInstance, FormRules } from 'element-plus'
import { getTimesheets, createTimesheet } from '../api/timesheets'
import type { TimesheetDto } from '../api/timesheets'
import { getProjects } from '../api/projects'
import { hasHttpResponse, errorMessage } from '../api/errors'
import { useUserStore } from '../stores/user'

const store = useUserStore()
const isSzMember = computed(() => store.role === 'SzMember')

const formRef = ref<FormInstance>()
const form = reactive({
  workDate: '',
  projectId: undefined as number | undefined,
  hours: 8,
  note: ''
})
const rules: FormRules = {
  workDate: [{ required: true, message: '请选择日期', trigger: 'change' }],
  projectId: [{ required: true, message: '请选择项目', trigger: 'change' }],
  hours: [{ required: true, message: '请输入工时', trigger: 'blur' }]
}

const submitting = ref(false)
const loading = ref(false)
const rows = ref<TimesheetDto[]>([])
const projects = ref<Awaited<ReturnType<typeof getProjects>>>([])
const query = reactive<{ from?: string; to?: string }>({})

function fmtDate(iso: string): string {
  return iso ? iso.slice(0, 10) : '—'
}

function resetQuery() {
  query.from = undefined
  query.to = undefined
  void refresh()
}

async function refresh() {
  loading.value = true
  try {
    const all = await getTimesheets(query)
    // SzMember 只能看自己的工时（真实后端已按身份过滤，此处为 mock 场景兜底）
    rows.value = isSzMember.value && store.user ? all.filter((t) => t.userId === store.user!.userId) : all
  } catch (err) {
    if (!hasHttpResponse(err)) ElMessage.error(errorMessage(err, '工时记录加载失败'))
  } finally {
    loading.value = false
  }
}

async function onSubmit() {
  try {
    await formRef.value?.validate()
  } catch {
    return
  }
  submitting.value = true
  try {
    await createTimesheet({
      projectId: form.projectId!,
      workDate: form.workDate,
      hours: form.hours,
      note: form.note || undefined
    })
    ElMessage.success('工时提交成功')
    form.note = ''
    await refresh()
  } catch (err) {
    if (!hasHttpResponse(err)) ElMessage.error(errorMessage(err, '提交失败'))
  } finally {
    submitting.value = false
  }
}

onMounted(async () => {
  const today = new Date()
  form.workDate = `${today.getFullYear()}-${String(today.getMonth() + 1).padStart(2, '0')}-${String(today.getDate()).padStart(2, '0')}`
  const projectRows = await getProjects().catch(() => [])
  projects.value = projectRows
  if (projectRows.length) form.projectId = projectRows[0].id
  void refresh()
})
</script>

<style scoped>
.timesheets-view {
  display: flex;
  flex-direction: column;
  gap: 16px;
}

.card-title {
  font-size: 15px;
  font-weight: 600;
}

.card-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  flex-wrap: wrap;
  gap: 8px;
}

.filters {
  margin: 0;
}

.filters .el-form-item {
  margin-bottom: 0;
  margin-right: 8px;
}

.sub-text {
  font-size: 12px;
  color: #909399;
}
</style>