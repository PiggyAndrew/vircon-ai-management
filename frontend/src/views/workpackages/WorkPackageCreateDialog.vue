<template>
  <el-dialog v-model="visible" :title="dialogTitle" width="580px">
    <el-form :model="form" label-width="90px">
      <el-form-item label="类型" required>
        <el-select v-model="form.typeId" style="width: 100%">
          <el-option v-for="t in types" :key="t.id" :label="t.name" :value="t.id" />
        </el-select>
      </el-form-item>
      <el-form-item label="主题" required>
        <el-input v-model="form.subject" placeholder="请输入工作包主题" />
      </el-form-item>
      <el-form-item label="描述">
        <el-input v-model="form.description" type="textarea" :rows="2" />
      </el-form-item>
      <el-form-item v-if="canPickParent" label="父工作包">
        <el-select v-model="form.parentId" clearable placeholder="（可选，作为子工作包）" style="width: 100%">
          <el-option v-for="w in candidateParents" :key="w.id" :label="w.subject" :value="w.id" />
        </el-select>
      </el-form-item>
      <el-form-item label="状态">
        <el-select v-model="form.statusId" style="width: 100%">
          <el-option v-for="s in statuses" :key="s.id" :label="s.name" :value="s.id" />
        </el-select>
      </el-form-item>
      <el-form-item label="优先级">
        <el-select v-model="form.priorityId" style="width: 100%">
          <el-option v-for="p in priorities" :key="p.id" :label="p.name" :value="p.id" />
        </el-select>
      </el-form-item>
      <el-form-item label="负责人">
        <el-select v-model="form.assigneeId" clearable style="width: 100%">
          <el-option v-for="m in members" :key="m.userId" :label="m.displayName" :value="m.userId" />
        </el-select>
      </el-form-item>
      <el-form-item label="责任人">
        <el-select v-model="form.responsibleId" clearable style="width: 100%">
          <el-option v-for="m in members" :key="m.userId" :label="m.displayName" :value="m.userId" />
        </el-select>
      </el-form-item>
      <el-form-item label="开始日期">
        <el-date-picker v-model="form.startDate" type="date" value-format="YYYY-MM-DD" style="width: 100%" />
      </el-form-item>
      <el-form-item label="截止日期">
        <el-date-picker v-model="form.dueDate" type="date" value-format="YYYY-MM-DD" style="width: 100%" />
      </el-form-item>
      <el-form-item label="预估工时">
        <el-input-number v-model="form.estimatedHours" :min="0" style="width: 100%" />
      </el-form-item>
      <el-form-item label="版本">
        <el-select v-model="form.versionId" clearable style="width: 100%">
          <el-option v-for="v in versions" :key="v.id" :label="v.name" :value="v.id" />
        </el-select>
      </el-form-item>
      <el-form-item label="类别">
        <el-select v-model="form.categoryId" clearable style="width: 100%">
          <el-option v-for="c in categories" :key="c.id" :label="c.name" :value="c.id" />
        </el-select>
      </el-form-item>
    </el-form>
    <template #footer>
      <el-button @click="visible = false">取消</el-button>
      <el-button type="primary" :loading="saving" @click="doCreate">创建</el-button>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, reactive, computed, watch, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import { workPackageApi } from '../../api'

const props = defineProps<{
  projectId: number
  parentId?: number
  types: any[]
  statuses: any[]
  priorities: any[]
  versions: any[]
  categories: any[]
  members: any[]
}>()

const emit = defineEmits<{ (e: 'created'): void }>()

const visible = defineModel<boolean>({ required: true })
const saving = ref(false)
const form = reactive<any>({
  typeId: 1,
  subject: '',
  description: '',
  parentId: undefined,
  statusId: undefined,
  priorityId: 2,
  assigneeId: undefined,
  responsibleId: undefined,
  startDate: undefined,
  dueDate: undefined,
  estimatedHours: undefined,
  versionId: undefined,
  categoryId: undefined
})

const candidateParents = ref<any[]>([])
const dialogTitle = computed(() => (form.parentId ? '新建子工作包' : '新建工作包'))
const canPickParent = computed(() => !props.parentId)

async function loadParents() {
  candidateParents.value = (await workPackageApi.listWorkPackages({ projectId: props.projectId })).filter((w) => !w.parentId)
}

async function doCreate() {
  if (!form.subject.trim()) return ElMessage.warning('请输入工作包主题')
  if (!form.typeId) return ElMessage.warning('请选择类型')
  saving.value = true
  try {
    await workPackageApi.createWorkPackage({ ...form, projectId: props.projectId })
    ElMessage.success('工作包已创建')
    visible.value = false
    emit('created')
  } catch (e: any) {
    ElMessage.error(e.message)
  } finally {
    saving.value = false
  }
}

watch(visible, (v) => {
  if (v) {
    Object.assign(form, {
      typeId: 1, subject: '', description: '', parentId: props.parentId, statusId: undefined,
      priorityId: 2, assigneeId: undefined, responsibleId: undefined, startDate: undefined, dueDate: undefined,
      estimatedHours: undefined, versionId: undefined, categoryId: undefined
    })
    loadParents()
  }
})

onMounted(loadParents)
</script>