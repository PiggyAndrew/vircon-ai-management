<template>
  <div class="project-list">
    <el-page-header content="项目" />
    <div class="toolbar">
      <el-button type="primary" @click="openCreate()">新建项目</el-button>
      <el-button @click="openCreate(true)">从模板新建</el-button>
    </div>

    <el-card>
      <el-table :data="projects" v-loading="loading" row-key="id" @row-click="openProject">
        <el-table-column prop="identifier" label="标识" width="120" />
        <el-table-column prop="name" label="项目名称" min-width="160" />
        <el-table-column label="甲方" prop="clientName" min-width="120" />
        <el-table-column label="状态" width="110">
          <template #default="{ row }">
            <el-tag :color="statusColor(row.statusId)" effect="dark" size="small">{{ statusName(row.statusId) }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="生命周期" width="100">
          <template #default="{ row }">{{ phaseName(row.lifecyclePhaseId) }}</template>
        </el-table-column>
        <el-table-column label="模板" width="90">
          <template #default="{ row }">
            <el-tag v-if="row.isTemplate" type="warning" size="small">模板</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="成员" width="180">
          <template #default="{ row }">
            <el-tag v-for="m in row.members || []" :key="m.userId" size="small" class="member-tag">{{ m.displayName }}</el-tag>
          </template>
        </el-table-column>
      </el-table>
    </el-card>

    <el-dialog v-model="createVisible" :title="fromTemplate ? '从模板新建项目' : '新建项目'" width="520px">
      <el-form :model="form" label-width="90px">
        <el-form-item label="项目标识" required>
          <el-input v-model="form.identifier" placeholder="如 DEMO-004" />
        </el-form-item>
        <el-form-item label="项目名称" required>
          <el-input v-model="form.name" />
        </el-form-item>
        <el-form-item label="甲方">
          <el-input v-model="form.clientName" />
        </el-form-item>
        <el-form-item v-if="fromTemplate" label="源模板">
          <el-select v-model="form.fromTemplateId" placeholder="选择模板项目" style="width: 100%">
            <el-option v-for="p in templates" :key="p.id" :label="p.name" :value="p.id" />
          </el-select>
        </el-form-item>
        <el-form-item label="开始日期">
          <el-date-picker v-model="form.startDate" type="date" value-format="YYYY-MM-DD" style="width: 100%" />
        </el-form-item>
        <el-form-item label="截止日期">
          <el-date-picker v-model="form.dueDate" type="date" value-format="YYYY-MM-DD" style="width: 100%" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="createVisible = false">取消</el-button>
        <el-button type="primary" @click="doCreate">创建</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { projectApi, settingsApi } from '../../api'
import { useWorkspaceStore } from '../../stores/workspace'

const router = useRouter()
const ws = useWorkspaceStore()

const projects = ref<any[]>([])
const templates = ref<any[]>([])
const loading = ref(false)
const createVisible = ref(false)
const fromTemplate = ref(false)
const form = ref<any>({})

const statusMap = ref<any[]>([])
const phaseMap = ref<any[]>([])

async function load() {
  loading.value = true
  const [ps, sts, phs] = await Promise.all([
    projectApi.listProjects(),
    settingsApi.listProjectStatuses(),
    settingsApi.listLifecyclePhases()
  ])
  projects.value = ps
  templates.value = ps.filter((p) => p.isTemplate)
  statusMap.value = sts
  phaseMap.value = phs
  loading.value = false
}

const statusName = (id?: number) => statusMap.value.find((s) => s.id === id)?.name ?? ''
const statusColor = (id?: number) => statusMap.value.find((s) => s.id === id)?.color ?? '#909399'
const phaseName = (id?: number) => phaseMap.value.find((p) => p.id === id)?.name ?? ''

function openCreate(isTemplate = false) {
  fromTemplate.value = isTemplate
  form.value = {}
  createVisible.value = true
}

async function doCreate() {
  await projectApi.createProject(form.value)
  createVisible.value = false
  await load()
}

function openProject(row: any) {
  ws.setProject(row.id)
  ws.setTab('table')
  router.push(`/projects/${row.id}`)
}

onMounted(load)
</script>

<style scoped>
.toolbar {
  margin: 12px 0;
}
.member-tag {
  margin-right: 4px;
}
</style>
