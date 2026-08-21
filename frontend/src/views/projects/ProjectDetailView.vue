<template>
  <div class="project-detail" v-loading="loading">
    <el-page-header @back="goBack">
      <template #content>
        <div class="header">
          <span class="title">{{ project?.name }}</span>
          <el-tag :color="statusColor" effect="dark" size="small">{{ project?.statusId ? statusName(project.statusId) : '' }}</el-tag>
          <el-tag v-if="project?.isTemplate" type="warning" size="small">模板</el-tag>
        </div>
      </template>
      <template #extra>
        <div class="meta">
          <span>标识：{{ project?.identifier }}</span>
          <span>甲方：{{ project?.clientName || '-' }}</span>
          <span v-if="project?.startDate">{{ project.startDate }} ~ {{ project.dueDate || '长期' }}</span>
          <el-button v-if="perm.has('edit_project')" link type="primary" size="small" @click="editVisible = true">
            <el-icon style="margin-right: 3px"><Edit /></el-icon>编辑项目
          </el-button>
        </div>
      </template>
    </el-page-header>

    <div class="module-content">
      <router-view v-slot="{ Component }">
        <component :is="Component" :project-id="projectId" @open-detail="openWpDetail" />
      </router-view>
    </div>

    <WorkPackageDetailDrawer v-model="detailVisible" :work-package-id="currentWpId" />

    <el-dialog v-model="editVisible" title="编辑项目" width="520px">
      <el-form :model="editForm" label-width="90px">
        <el-form-item label="项目名称" required>
          <el-input v-model="editForm.name" />
        </el-form-item>
        <el-form-item label="甲方">
          <el-input v-model="editForm.clientName" />
        </el-form-item>
        <el-form-item label="项目状态">
          <el-select v-model="editForm.statusId" style="width: 100%">
            <el-option v-for="s in statusMap" :key="s.id" :label="s.name" :value="s.id" />
          </el-select>
        </el-form-item>
        <el-form-item label="开始日期">
          <el-date-picker v-model="editForm.startDate" type="date" value-format="YYYY-MM-DD" style="width: 100%" />
        </el-form-item>
        <el-form-item label="截止日期">
          <el-date-picker v-model="editForm.dueDate" type="date" value-format="YYYY-MM-DD" style="width: 100%" />
        </el-form-item>
        <el-form-item label="描述">
          <el-input v-model="editForm.description" type="textarea" :rows="3" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="editVisible = false">取消</el-button>
        <el-button type="primary" @click="doUpdate">保存</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'
import { projectApi, settingsApi } from '../../api'
import { useUserStore } from '../../stores/user'
import { usePermissionStore } from '../../stores/permission'
import WorkPackageDetailDrawer from '../workpackages/WorkPackageDetailDrawer.vue'

const route = useRoute()
const router = useRouter()
const userStore = useUserStore()
const permStore = usePermissionStore()

const projectId = computed(() => Number(route.params.id))
const project = ref<any>(null)
const statusMap = ref<any[]>([])
const loading = ref(false)
const detailVisible = ref(false)
const currentWpId = ref<number | null>(null)
const editVisible = ref(false)
const editForm = ref<any>({})

const perm = computed(() => permStore)

const statusName = (id?: number) => statusMap.value.find((s) => s.id === id)?.name ?? ''
const statusColor = computed(() => statusMap.value.find((s) => s.id === project.value?.statusId)?.color ?? '')

async function load() {
  loading.value = true
  const [p, sts] = await Promise.all([projectApi.getProject(projectId.value), settingsApi.listProjectStatuses()])
  project.value = p
  statusMap.value = sts
  loading.value = false
  if (userStore.userId) await permStore.loadForProject(projectId.value, userStore.userId)
}

function openWpDetail(id: number) {
  currentWpId.value = id
  detailVisible.value = true
}

function doUpdate() {
  editForm.value.startDate = editForm.value.startDate || null
  editForm.value.dueDate = editForm.value.dueDate || null
  projectApi.updateProject(projectId.value, editForm.value).then(() => {
    ElMessage.success('项目已保存')
    editVisible.value = false
    load()
  })
}

function goBack() {
  router.push('/projects')
}

watch(() => route.params.id, () => { load() })

onMounted(async () => {
  await load()
  watch(project, (p) => { if (p) editForm.value = { ...p } })
})
</script>

<style scoped>
.project-detail { min-height: 100%; }
.header { display: flex; align-items: center; gap: 10px; }
.title { font-size: 18px; font-weight: 600; }
.meta { display: flex; align-items: center; gap: 16px; color: #666; font-size: 13px; }
.module-content { margin-top: 16px; }
</style>