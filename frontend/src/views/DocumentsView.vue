<template>
  <div class="documents-view">
    <el-card shadow="never">
      <div class="toolbar">
        <el-form inline class="filters" @submit.prevent>
          <el-form-item label="项目">
            <el-select v-model="selectedProjectId" clearable placeholder="选择项目" style="width: 220px" @change="onProjectChange">
              <el-option v-for="p in projects" :key="p.id" :label="`${p.code} ${p.name}`" :value="p.id" />
            </el-select>
          </el-form-item>
          <el-form-item>
            <el-button icon="UploadFilled" type="primary" :disabled="!selectedProjectId" @click="uploadVisible = true">
              上传资料
            </el-button>
          </el-form-item>
        </el-form>
      </div>
    </el-card>

    <el-card v-if="readiness" shadow="never">
      <div class="readiness-head">
        <span class="card-title">资料齐备度</span>
        <el-tag :type="readiness.gatePassed ? 'success' : 'warning'" size="small">
          {{ readiness.gatePassed ? '已达标（可派单）' : '未达标（&lt;95%）' }}
        </el-tag>
      </div>
      <el-progress :percentage="readiness.readiness" :stroke-width="14" :status="readiness.gatePassed ? 'success' : undefined" />
      <div class="readiness-items">
        <el-tag
          v-for="item in readiness.items"
          :key="item.docType"
          :type="item.status === 0 ? 'success' : item.status === 1 ? 'danger' : 'warning'"
          size="small"
        >
          {{ item.docTypeName }}：{{ item.statusName }}
        </el-tag>
      </div>
    </el-card>

    <el-card shadow="never">
      <template #header>
        <div class="card-header">
          <span class="card-title">项目资料</span>
        </div>
      </template>
      <el-table :data="rows" border style="width: 100%" :loading="loading">
        <el-table-column prop="fileName" label="文件名" min-width="240" show-overflow-tooltip />
        <el-table-column label="资料类型" width="100">
          <template #default="{ row }">
            <el-tag size="small">{{ row.docTypeName }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="状态" width="90">
          <template #default="{ row }">
            <el-tag :type="row.docStatus === 0 ? 'success' : row.docStatus === 1 ? 'danger' : 'warning'" size="small">
              {{ row.docStatusName }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column label="上传人" width="110">
          <template #default="{ row }">{{ row.uploadedBy ?? '—' }}</template>
        </el-table-column>
        <el-table-column label="上传时间" width="160">
          <template #default="{ row }">{{ fmtDateTime(row.uploadedAt) }}</template>
        </el-table-column>
      </el-table>
      <el-empty v-if="!loading && rows.length === 0 && selectedProjectId" description="该项目暂无资料" />
    </el-card>

    <el-dialog v-model="uploadVisible" title="上传资料" width="520px" :close-on-click-modal="false">
      <el-form label-width="90px">
        <el-form-item label="项目" required>
          <el-select v-model="uploadProjectId" placeholder="选择项目" style="width: 100%">
            <el-option v-for="p in projects" :key="p.id" :label="`${p.code} ${p.name}`" :value="p.id" />
          </el-select>
        </el-form-item>
        <el-form-item label="资料类型">
          <el-select v-model="uploadDocType" placeholder="选择类型" style="width: 100%">
            <el-option v-for="(name, idx) in DOC_TYPE_NAMES" :key="idx" :label="name" :value="idx" />
          </el-select>
        </el-form-item>
        <el-form-item label="选择文件" required>
          <input ref="fileInputRef" type="file" accept=".dwg,.pdf,.doc,.docx,.xlsx,.jpg,.png" class="file-input" @change="onFileChange" />
          <div v-if="selectedFile" class="file-name">{{ selectedFile.name }}</div>
        </el-form-item>
        <el-form-item v-if="uploading" label="上传进度">
          <el-progress :percentage="progress" :stroke-width="14" style="width: 100%" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="uploadVisible = false" :disabled="uploading">取消</el-button>
        <el-button type="primary" :loading="uploading" @click="onUpload">上传</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { ElMessage } from 'element-plus'
import {
  getDocuments,
  getReadiness,
  uploadDocument,
  isAllowedDocFile
} from '../api/documents'
import type { DocumentDto, ProjectReadiness } from '../api/documents'
import { getProjects } from '../api/projects'
import { hasHttpResponse, errorMessage } from '../api/errors'

const DOC_TYPE_NAMES = ['建筑图', '结构图', '机电图', '规范', '其他'] as const

const loading = ref(false)
const rows = ref<DocumentDto[]>([])
const readiness = ref<ProjectReadiness | null>(null)
const projects = ref<Awaited<ReturnType<typeof getProjects>>>([])
const selectedProjectId = ref<number | undefined>(undefined)

const uploadVisible = ref(false)
const uploadProjectId = ref<number | undefined>(undefined)
const uploadDocType = ref<number | undefined>(undefined)
const selectedFile = ref<File | null>(null)
const fileInputRef = ref<HTMLInputElement>()
const uploading = ref(false)
const progress = ref(0)

const uploadDisabled = computed(() => !uploadProjectId.value || !selectedFile.value)

function fmtDateTime(iso: string | null): string {
  return iso ? iso.replace('T', ' ').slice(0, 16) : '—'
}

function onProjectChange() {
  uploadProjectId.value = selectedProjectId.value
  void refreshAll()
}

async function refreshAll() {
  if (!selectedProjectId.value) {
    rows.value = []
    readiness.value = null
    return
  }
  loading.value = true
  try {
    const [docRows, readinessData] = await Promise.all([getDocuments(selectedProjectId.value), getReadiness(selectedProjectId.value)])
    rows.value = docRows
    readiness.value = readinessData
  } catch (err) {
    if (!hasHttpResponse(err)) ElMessage.error(errorMessage(err, '资料加载失败'))
  } finally {
    loading.value = false
  }
}

function onFileChange(event: Event) {
  const input = event.target as HTMLInputElement
  const file = input.files?.[0] ?? null
  if (!file) {
    selectedFile.value = null
    return
  }
  if (!isAllowedDocFile(file.name)) {
    ElMessage.warning('不支持的文件类型（仅 dwg/pdf/doc/docx/xlsx/jpg/png）')
    input.value = ''
    selectedFile.value = null
    return
  }
  selectedFile.value = file
}

async function onUpload() {
  if (uploadDisabled.value) {
    ElMessage.warning('请选择项目与文件')
    return
  }
  uploading.value = true
  progress.value = 0
  try {
    await uploadDocument({
      projectId: uploadProjectId.value!,
      file: selectedFile.value!,
      docType: uploadDocType.value,
      onUploadProgress: (p) => {
        progress.value = p
      }
    })
    ElMessage.success('上传成功')
    uploadVisible.value = false
    selectedFile.value = null
    if (fileInputRef.value) fileInputRef.value.value = ''
    selectedProjectId.value = uploadProjectId.value
    await refreshAll()
  } catch (err) {
    if (!hasHttpResponse(err)) ElMessage.error(errorMessage(err, '上传失败'))
  } finally {
    uploading.value = false
  }
}

onMounted(async () => {
  const projectRows = await getProjects().catch(() => [])
  projects.value = projectRows
  if (projectRows.length) {
    selectedProjectId.value = projectRows[0].id
    uploadProjectId.value = projectRows[0].id
    void refreshAll()
  }
})
</script>

<style scoped>
.documents-view {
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

.readiness-head {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 12px;
}

.card-title {
  font-size: 15px;
  font-weight: 600;
}

.readiness-items {
  display: flex;
  flex-wrap: wrap;
  gap: 8px;
  margin-top: 14px;
}

.file-input {
  width: 100%;
}

.file-name {
  font-size: 13px;
  color: #606266;
  margin-top: 4px;
}
</style>