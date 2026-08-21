<template>
  <div class="time">
    <div class="toolbar">
      <span class="hint">时间追踪（记工时 → 自动更新工作包已记工时与进度）</span>
      <el-date-picker v-model="range" type="daterange" size="small" value-format="YYYY-MM-DD" range-separator="至" start-placeholder="开始" end-placeholder="结束" @change="load" />
      <span class="total">合计：<b>{{ totalHours }}</b> h</span>
      <el-button size="small" type="primary" @click="showLog = true">
        <el-icon style="margin-right: 4px"><Plus /></el-icon>记工时
      </el-button>
    </div>

    <el-table :data="entries" border v-loading="loading" size="small">
      <el-table-column label="工作包" min-width="200">
        <template #default="{ row }"><span class="wp-link" @click="$emit('open-detail', row.workPackageId)">{{ wpSubject(row.workPackageId) }}</span></template>
      </el-table-column>
      <el-table-column label="成员" prop="userDisplayName" width="100" />
      <el-table-column label="日期" width="120">
        <template #default="{ row }">{{ row.spentOn?.slice(0, 10) }}</template>
      </el-table-column>
      <el-table-column label="小时" width="80">
        <template #default="{ row }"><b>{{ row.hours }}</b></template>
      </el-table-column>
      <el-table-column label="备注" prop="comment" min-width="160" />
      <el-table-column label="操作" width="80" align="center">
        <template #default="{ row }">
          <el-button link type="danger" size="small" @click="onDelete(row)">删除</el-button>
        </template>
      </el-table-column>
    </el-table>

    <el-dialog v-model="showLog" title="记工时" width="440px">
      <el-form label-width="80px">
        <el-form-item label="工作包" required>
          <el-select v-model="form.workPackageId" filterable style="width: 100%" placeholder="选择工作包">
            <el-option v-for="w in workPackages" :key="w.id" :label="`#${w.id} ${w.subject}`" :value="w.id" />
          </el-select>
        </el-form-item>
        <el-form-item label="小时" required>
          <el-input-number v-model="form.hours" :min="0.5" :step="0.5" :max="24" />
        </el-form-item>
        <el-form-item label="日期" required>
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
import { ref, computed, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { workPackageApi } from '../../../api'

const props = defineProps<{ projectId: number }>()
const emit = defineEmits<{ (e: 'open-detail', id: number): void }>()

const entries = ref<any[]>([])
const workPackages = ref<any[]>([])
const loading = ref(false)
const showLog = ref(false)
const range = ref<[string, string] | null>(null)
const form = ref<any>({ workPackageId: undefined, hours: 4, spentOn: new Date().toISOString().slice(0, 10), comment: '' })

const wpSubject = (id: number) => workPackages.value.find((w) => w.id === id)?.subject ?? `#${id}`
const totalHours = computed(() => entries.value.reduce((s, e) => s + e.hours, 0).toFixed(1))

async function load() {
  loading.value = true
  workPackages.value = await workPackageApi.listWorkPackages({ projectId: props.projectId })
  let list = await workPackageApi.listTimeEntries({ projectId: props.projectId })
  if (range.value && range.value[0] && range.value[1]) {
    list = list.filter((e) => e.spentOn.slice(0, 10) >= range.value![0] && e.spentOn.slice(0, 10) <= range.value![1])
  }
  entries.value = list
  loading.value = false
}

async function onLog() {
  const wp = workPackages.value.find((w) => w.id === form.value.workPackageId)
  if (!wp) return ElMessage.warning('请选择工作包')
  await workPackageApi.createTimeEntry({
    workPackageId: form.value.workPackageId,
    projectId: props.projectId,
    hours: form.value.hours,
    spentOn: form.value.spentOn,
    comment: form.value.comment
  }, '3')
  showLog.value = false
  form.value = { workPackageId: undefined, hours: 4, spentOn: new Date().toISOString().slice(0, 10), comment: '' }
  ElMessage.success('工时已记录')
  await load()
}

async function onDelete(row: any) {
  await ElMessageBox.confirm('确认删除该工时记录？', '提示', { type: 'warning' })
  await workPackageApi.deleteTimeEntry(row.id)
  ElMessage.success('已删除')
  await load()
}

onMounted(load)
</script>

<style scoped>
.toolbar { display: flex; align-items: center; gap: 12px; margin-bottom: 10px; flex-wrap: wrap; }
.hint { color: var(--op-gray-3); font-size: 13px; }
.total { color: var(--op-gray-2); font-size: 13px; }
.wp-link { color: var(--op-main); cursor: pointer; }
</style>