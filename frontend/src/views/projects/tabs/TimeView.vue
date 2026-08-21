<template>
  <div class="time">
    <div class="toolbar">
      <span class="hint">时间追踪（记工时 → 自动更新工作包已记工时与进度）</span>
      <el-button size="small" type="primary" @click="showLog = true">记工时</el-button>
    </div>

    <el-table :data="entries" border v-loading="loading">
      <el-table-column label="工作包" min-width="200">
        <template #default="{ row }">{{ wpSubject(row.workPackageId) }}</template>
      </el-table-column>
      <el-table-column label="成员" prop="userDisplayName" width="100" />
      <el-table-column label="日期" width="120">
        <template #default="{ row }">{{ row.spentOn?.slice(0, 10) }}</template>
      </el-table-column>
      <el-table-column label="小时" prop="hours" width="80" />
      <el-table-column label="备注" prop="comment" min-width="160" />
      <el-table-column label="操作" width="80">
        <template #default="{ row }">
          <el-button link type="danger" size="small" @click="onDelete(row)">删除</el-button>
        </template>
      </el-table-column>
    </el-table>

    <el-dialog v-model="showLog" title="记工时" width="420px">
      <el-form label-width="80px">
        <el-form-item label="工作包">
          <el-select v-model="form.workPackageId" style="width: 100%">
            <el-option v-for="w in workPackages" :key="w.id" :label="w.subject" :value="w.id" />
          </el-select>
        </el-form-item>
        <el-form-item label="小时">
          <el-input-number v-model="form.hours" :min="0.5" :step="0.5" />
        </el-form-item>
        <el-form-item label="日期">
          <el-date-picker v-model="form.spentOn" type="date" value-format="YYYY-MM-DD" />
        </el-form-item>
        <el-form-item label="备注">
          <el-input v-model="form.comment" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="showLog = false">取消</el-button>
        <el-button type="primary" @click="onLog">记录</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { workPackageApi } from '../../../api'

const props = defineProps<{ projectId: number }>()

const entries = ref<any[]>([])
const workPackages = ref<any[]>([])
const loading = ref(false)
const showLog = ref(false)
const form = ref<any>({ workPackageId: undefined, hours: 4, spentOn: new Date().toISOString().slice(0, 10), comment: '' })

const wpSubject = (id: number) => workPackages.value.find((w) => w.id === id)?.subject ?? `#${id}`

async function load() {
  loading.value = true
  workPackages.value = await workPackageApi.listWorkPackages({ projectId: props.projectId })
  entries.value = await workPackageApi.listTimeEntries({ projectId: props.projectId })
  loading.value = false
}

async function onLog() {
  const wp = workPackages.value.find((w) => w.id === form.value.workPackageId)
  if (!wp) return
  await workPackageApi.createTimeEntry({
    workPackageId: form.value.workPackageId,
    projectId: props.projectId,
    hours: form.value.hours,
    spentOn: form.value.spentOn,
    comment: form.value.comment
  }, '3')
  showLog.value = false
  form.value = { workPackageId: undefined, hours: 4, spentOn: new Date().toISOString().slice(0, 10), comment: '' }
  await load()
}

async function onDelete(row: any) {
  await workPackageApi.deleteTimeEntry(row.id)
  await load()
}

onMounted(load)
</script>

<style scoped>
.toolbar { display: flex; align-items: center; gap: 12px; margin-bottom: 10px; }
.hint { color: #999; font-size: 13px; }
</style>
