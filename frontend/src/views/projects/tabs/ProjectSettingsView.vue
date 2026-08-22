<template>
  <div class="project-settings" v-loading="loading">
    <div class="settings-layout">
      <!-- 左侧边栏（对齐 OpenProject Project settings sidebar） -->
      <nav class="settings-sidebar">
        <div class="sidebar-section-title">项目设置</div>
        <div
          v-for="item in sidebarItems"
          :key="item.key"
          class="sidebar-item"
          :class="{ active: activeSection === item.key }"
          @click="activeSection = item.key"
        >
          {{ item.label }}
        </div>
      </nav>

      <!-- 右侧内容区 -->
      <div class="settings-content">

        <!-- ===== 信息（对齐 General） ===== -->
        <template v-if="activeSection === 'info'">
          <h3>项目信息</h3>
          <el-form :model="form" label-width="110px" class="setting-form">
            <el-form-item label="项目名称" required>
              <el-input v-model="form.name" />
            </el-form-item>
            <el-form-item label="项目标识">
              <el-input v-model="form.identifier" disabled />
            </el-form-item>
            <el-form-item label="甲方">
              <el-input v-model="form.clientName" />
            </el-form-item>
            <el-form-item label="项目状态">
              <el-select v-model="form.statusId" style="width: 100%">
                <el-option v-for="s in statuses" :key="s.id" :label="s.name" :value="s.id" />
              </el-select>
            </el-form-item>
            <el-form-item label="开始日期">
              <el-date-picker v-model="form.startDate" type="date" value-format="YYYY-MM-DD" style="width: 100%" />
            </el-form-item>
            <el-form-item label="截止日期">
              <el-date-picker v-model="form.dueDate" type="date" value-format="YYYY-MM-DD" style="width: 100%" />
            </el-form-item>
            <el-form-item label="描述">
              <el-input v-model="form.description" type="textarea" :rows="3" />
            </el-form-item>
            <el-form-item>
              <el-button type="primary" @click="saveGeneral">保存</el-button>
              <el-button v-if="form.isActive !== false" type="warning" plain style="margin-left: 12px" @click="doArchive">归档项目</el-button>
              <el-button v-else type="success" plain style="margin-left: 12px" @click="doActivate">激活项目</el-button>
            </el-form-item>
          </el-form>
        </template>

        <!-- ===== 模块（对齐 Modules） ===== -->
        <template v-if="activeSection === 'modules'">
          <h3>启用模块</h3>
          <p class="hint">勾选的模块会在左侧项目菜单中显示；未启用的模块其页面与权限不生效。</p>
          <div class="module-grid">
            <el-checkbox
              v-for="m in moduleDefs"
              :key="m.key"
              :model-value="enabledSet.has(m.key)"
              :disabled="!perm.has('edit_project')"
              @change="(v: any) => toggleModule(m.key, v)"
            >
              {{ m.name }}
              <span v-if="m.isDefault" class="default-tag">默认</span>
            </el-checkbox>
          </div>
          <div class="module-actions">
            <el-button type="primary" :disabled="!perm.has('edit_project')" @click="saveModules">保存模块</el-button>
          </div>
        </template>

        <!-- ===== 版本（对齐 Versions） ===== -->
        <template v-if="activeSection === 'versions'">
          <h3>版本 / 里程碑</h3>
          <el-table :data="versions" border size="small">
            <el-table-column prop="name" label="版本名称" min-width="140" />
            <el-table-column prop="startDate" label="开始" width="120" />
            <el-table-column prop="dueDate" label="截止" width="120" />
          </el-table>
          <div class="add-row">
            <el-input v-model="newVersion.name" placeholder="版本名称" size="small" style="width: 160px" />
            <el-date-picker v-model="newVersion.dueDate" type="date" value-format="YYYY-MM-DD" size="small" style="width: 140px" placeholder="截止日期" />
            <el-button size="small" type="primary" @click="addVersion">添加版本</el-button>
          </div>
        </template>

        <!-- ===== 类别（对齐 Work packages → Categories） ===== -->
        <template v-if="activeSection === 'categories'">
          <h3>工作包类别</h3>
          <el-table :data="categories" border size="small">
            <el-table-column prop="name" label="类别名称" />
          </el-table>
          <div class="add-row">
            <el-input v-model="newCategory" placeholder="类别名称" size="small" style="width: 160px" />
            <el-button size="small" type="primary" @click="addCategory">添加类别</el-button>
          </div>
        </template>

        <!-- ===== 工作包类型（对齐 Work packages → Types） ===== -->
        <template v-if="activeSection === 'types'">
          <h3>工作包类型</h3>
          <el-table :data="wpTypes" border size="small">
            <el-table-column prop="name" label="类型名称" min-width="120" />
            <el-table-column prop="kind" label="种类" width="100" />
            <el-table-column label="里程碑" width="80">
              <template #default="{ row }">
                <el-tag v-if="row.isMilestone" size="small" type="warning">是</el-tag>
                <span v-else>否</span>
              </template>
            </el-table-column>
          </el-table>
        </template>

      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { projectApi, settingsApi } from '../../../api'
import type { ProjectModuleDef } from '../../../api/http/settings'
import { usePermissionStore } from '../../../stores/permission'
import { useUserStore } from '../../../stores/user'
import { useProjectModulesStore } from '../../../stores/projectModules'

const props = defineProps<{ projectId: number }>()

const perm = usePermissionStore()
const userStore = useUserStore()
const modulesStore = useProjectModulesStore()

// 侧边栏项（对齐 OpenProject Project settings sidebar）
const sidebarItems = [
  { key: 'info', label: '信息' },
  { key: 'modules', label: '模块' },
  { key: 'versions', label: '版本' },
  { key: 'categories', label: '类别' },
  { key: 'types', label: '工作包类型' }
]

const activeSection = ref('info')
const loading = ref(false)
const form = ref<any>({})
const statuses = ref<any[]>([])
const versions = ref<any[]>([])
const categories = ref<any[]>([])
const wpTypes = ref<any[]>([])
const newVersion = ref<any>({ name: '', dueDate: undefined })
const newCategory = ref('')

// 模块
const moduleDefs = ref<ProjectModuleDef[]>([])
const enabledSet = ref<Set<string>>(new Set())

async function load() {
  loading.value = true
  const [p, sts, vers, cats, mods, types] = await Promise.all([
    projectApi.getProject(props.projectId),
    settingsApi.listProjectStatuses(),
    settingsApi.listVersions(props.projectId),
    settingsApi.listCategories(props.projectId),
    settingsApi.listModules(),
    settingsApi.listTypes()
  ])
  form.value = { ...p, startDate: p.startDate?.slice(0, 10) || undefined, dueDate: p.dueDate?.slice(0, 10) || undefined }
  statuses.value = sts
  versions.value = vers
  categories.value = cats
  moduleDefs.value = mods
  enabledSet.value = new Set(p.enabledModules || [])
  wpTypes.value = types
  loading.value = false
}

async function saveGeneral() {
  try {
    await projectApi.updateProject(props.projectId, {
      name: form.value.name,
      clientName: form.value.clientName,
      statusId: form.value.statusId,
      startDate: form.value.startDate || null,
      dueDate: form.value.dueDate || null,
      description: form.value.description
    })
    ElMessage.success('项目信息已保存')
    await load()
  } catch (e: any) {
    ElMessage.error(e.message)
  }
}

async function doArchive() {
  try {
    await ElMessageBox.confirm('归档后该项目在默认列表中不可见，确认归档？', '归档项目', { type: 'warning' })
    await projectApi.archiveProject(props.projectId)
    ElMessage.success('项目已归档')
    await load()
  } catch {}
}

async function doActivate() {
  try {
    await projectApi.activateProject(props.projectId)
    ElMessage.success('项目已激活')
    await load()
  } catch (e: any) {
    ElMessage.error(e.message)
  }
}

function toggleModule(key: string, v: boolean) {
  const next = new Set(enabledSet.value)
  if (v) next.add(key)
  else next.delete(key)
  enabledSet.value = next
}

async function saveModules() {
  try {
    const project = await projectApi.getProject(props.projectId)
    await projectApi.updateProject(props.projectId, { ...project, enabledModules: [...enabledSet.value] })
    ElMessage.success('模块已保存')
    await load()
    await modulesStore.refresh(props.projectId)
  } catch (e: any) {
    ElMessage.error(e.message)
  }
}

async function addVersion() {
  if (!newVersion.value.name.trim()) return ElMessage.warning('请输入版本名称')
  try {
    await settingsApi.addVersion({ projectId: props.projectId, name: newVersion.value.name, dueDate: newVersion.value.dueDate })
    newVersion.value = { name: '', dueDate: undefined }
    ElMessage.success('版本已添加')
    await load()
  } catch (e: any) {
    ElMessage.error(e.message)
  }
}

async function addCategory() {
  if (!newCategory.value.trim()) return ElMessage.warning('请输入类别名称')
  try {
    await settingsApi.addCategory({ projectId: props.projectId, name: newCategory.value })
    newCategory.value = ''
    ElMessage.success('类别已添加')
    await load()
  } catch (e: any) {
    ElMessage.error(e.message)
  }
}

onMounted(async () => {
  await load()
  if (userStore.userId) await perm.loadForProject(props.projectId, userStore.userId)
})
</script>

<style scoped>
.settings-layout {
  display: flex;
  gap: 0;
  min-height: 480px;
}

/* 左侧边栏（对齐 OpenProject settings sidebar 样式） */
.settings-sidebar {
  width: 200px;
  flex-shrink: 0;
  border-right: 1px solid var(--op-border);
  padding: 16px 0;
}
.sidebar-section-title {
  font-size: 13px;
  font-weight: 600;
  color: var(--op-gray-3);
  padding: 4px 20px 12px;
  text-transform: uppercase;
  letter-spacing: 0.5px;
}
.sidebar-item {
  padding: 8px 20px;
  cursor: pointer;
  font-size: 14px;
  color: var(--op-gray-1);
  border-left: 3px solid transparent;
  transition: background 0.15s, border-color 0.15s;
}
.sidebar-item:hover {
  background: var(--op-bg-dark);
}
.sidebar-item.active {
  background: var(--op-bg-dark);
  border-left-color: var(--op-main);
  color: var(--op-main);
  font-weight: 500;
}

/* 右侧内容区 */
.settings-content {
  flex: 1;
  padding: 20px 32px;
}
.settings-content h3 {
  margin: 0 0 16px;
  font-size: 16px;
}

.setting-form { max-width: 520px; }
.add-row { display: flex; gap: 8px; align-items: center; margin-top: 12px; }
.hint { color: var(--op-gray-3); font-size: 13px; margin: 0 0 12px; }
.module-grid { display: flex; flex-wrap: wrap; gap: 16px 24px; max-width: 560px; }
.default-tag { margin-left: 6px; font-size: 12px; color: var(--op-main); }
.module-actions { margin-top: 16px; }
</style>
