<template>
  <div class="settings">
    <el-page-header content="系统设置" />
    <el-tabs v-model="tab" class="settings-tabs">
      <el-tab-pane label="用户" name="users" lazy>
        <UserManageView />
      </el-tab-pane>

      <el-tab-pane label="角色" name="roles" lazy>
        <el-tabs v-model="roleTab" class="role-subtabs">
          <el-tab-pane label="项目角色" name="project">
            <RoleManageView />
          </el-tab-pane>
          <el-tab-pane label="全局角色" name="global">
            <GlobalRoleManageView />
          </el-tab-pane>
        </el-tabs>
      </el-tab-pane>

      <el-tab-pane label="工作流" name="workflow">
        <div class="section">
          <h3>状态</h3>
          <el-table :data="statuses" border size="small">
            <el-table-column prop="name" label="名称" />
            <el-table-column label="颜色" width="120">
              <template #default="{ row }"><span class="color-dot" :style="{ background: row.color }"></span></template>
            </el-table-column>
            <el-table-column label="终态" width="80">
              <template #default="{ row }">{{ row.isClosed ? '是' : '否' }}</template>
            </el-table-column>
            <el-table-column label="默认" width="80">
              <template #default="{ row }">{{ row.isDefault ? '是' : '' }}</template>
            </el-table-column>
            <el-table-column label="操作" width="120">
              <template #default="{ row }">
                <el-button link size="small" @click="toggleClosed(row)">{{ row.isClosed ? '设为非终态' : '设为终态' }}</el-button>
              </template>
            </el-table-column>
          </el-table>
          <div class="add-row">
            <el-input v-model="newStatus" placeholder="新状态名" size="small" style="width: 160px" />
            <el-button size="small" type="primary" @click="addStatus">添加状态</el-button>
          </div>
        </div>

        <div class="section">
          <h3>状态流转规则</h3>
          <p class="hint">配置"从状态 A 可流转到状态 B"（可配置工作流，后端将据此校验）</p>
          <el-table :data="transitionRows" border size="small">
            <el-table-column prop="fromName" label="从状态" width="120" />
            <el-table-column prop="toName" label="到状态" />
            <el-table-column label="操作" width="80">
              <template #default="{ row }">
                <el-button link type="danger" size="small" @click="removeTransition(row)">删除</el-button>
              </template>
            </el-table-column>
          </el-table>
          <div class="add-row">
            <el-select v-model="fromId" size="small" style="width: 120px">
              <el-option v-for="s in statuses" :key="s.id" :label="s.name" :value="s.id" />
            </el-select>
            <span>→</span>
            <el-select v-model="toId" size="small" style="width: 120px">
              <el-option v-for="s in statuses" :key="s.id" :label="s.name" :value="s.id" />
            </el-select>
            <el-button size="small" type="primary" @click="addTransition">添加流转</el-button>
          </div>
        </div>
      </el-tab-pane>

      <el-tab-pane label="类型" name="types">
        <el-table :data="types" border size="small">
          <el-table-column prop="name" label="类型" />
          <el-table-column prop="kind" label="Kind" width="100" />
          <el-table-column label="里程碑" width="90">
            <template #default="{ row }">{{ row.isMilestone ? '是' : '' }}</template>
          </el-table-column>
        </el-table>
        <div class="add-row">
          <el-input v-model="newType" placeholder="新类型名" size="small" style="width: 160px" />
          <el-button size="small" type="primary" @click="addType">添加类型</el-button>
        </div>
      </el-tab-pane>

      <el-tab-pane label="自定义字段" name="custom">
        <el-table :data="customFields" border size="small">
          <el-table-column prop="name" label="字段名" />
          <el-table-column prop="fieldType" label="类型" width="120" />
          <el-table-column label="选项" >
            <template #default="{ row }">{{ row.possibleValues?.join(', ') || '-' }}</template>
          </el-table-column>
        </el-table>
        <div class="add-row">
          <el-input v-model="newField" placeholder="字段名" size="small" style="width: 160px" />
          <el-select v-model="newFieldType" size="small" style="width: 120px">
            <el-option v-for="t in ['text','number','date','select','bool']" :key="t" :label="t" :value="t" />
          </el-select>
          <el-button size="small" type="primary" @click="addField">添加字段</el-button>
        </div>
      </el-tab-pane>

      <el-tab-pane label="优先级/版本/类别" name="misc">
        <div class="misc-grid">
          <div class="misc-col">
            <h3>优先级</h3>
            <div v-for="p in priorities" :key="p.id" class="misc-item">{{ p.name }}</div>
          </div>
          <div class="misc-col">
            <h3>版本</h3>
            <div v-for="v in versions" :key="v.id" class="misc-item">{{ v.name }}</div>
          </div>
          <div class="misc-col">
            <h3>类别</h3>
            <div v-for="c in categories" :key="c.id" class="misc-item">{{ c.name }}</div>
          </div>
        </div>
      </el-tab-pane>
    </el-tabs>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { settingsApi } from '../../api'
import UserManageView from './UserManageView.vue'
import RoleManageView from './RoleManageView.vue'
import GlobalRoleManageView from './GlobalRoleManageView.vue'

const tab = ref('users')
const roleTab = ref('project')
const statuses = ref<any[]>([])
const types = ref<any[]>([])
const customFields = ref<any[]>([])
const priorities = ref<any[]>([])
const versions = ref<any[]>([])
const categories = ref<any[]>([])
const transitions = ref<any[]>([])

const newStatus = ref('')
const newType = ref('')
const newField = ref('')
const newFieldType = ref('text')
const fromId = ref<number>()
const toId = ref<number>()

const statusName = (id: number) => statuses.value.find((s) => s.id === id)?.name ?? ''
const transitionRows = computed(() =>
  transitions.value.map((t) => ({ ...t, fromName: statusName(t.fromStatusId), toName: statusName(t.toStatusId) }))
)

async function load() {
  const [sts, ts, cfs, prs, vers, cats, trs] = await Promise.all([
    settingsApi.listStatuses(), settingsApi.listTypes(), settingsApi.listCustomFields(),
    settingsApi.listPriorities(), settingsApi.listVersions(), settingsApi.listCategories(),
    settingsApi.listTransitions()
  ])
  statuses.value = sts; types.value = ts; customFields.value = cfs
  priorities.value = prs; versions.value = vers; categories.value = cats; transitions.value = trs
}

async function addStatus() {
  if (!newStatus.value) return
  await settingsApi.addStatus({ name: newStatus.value, isClosed: false, isDefault: false, color: '#409eff' })
  newStatus.value = ''
  await load()
}

async function toggleClosed(row: any) {
  await settingsApi.updateStatus(row.id, { isClosed: !row.isClosed })
  await load()
}

async function addTransition() {
  if (!fromId.value || !toId.value) return
  if (transitions.value.some((t) => t.fromStatusId === fromId.value && t.toStatusId === toId.value)) return
  transitions.value.push({ id: Date.now(), fromStatusId: fromId.value, toStatusId: toId.value })
  await settingsApi.setTransitions(transitions.value.map(({ fromStatusId, toStatusId, roleName }) => ({ fromStatusId, toStatusId, roleName })))
  await load()
}

async function removeTransition(row: any) {
  transitions.value = transitions.value.filter((t) => t.id !== row.id)
  await settingsApi.setTransitions(transitions.value.map(({ fromStatusId, toStatusId, roleName }) => ({ fromStatusId, toStatusId, roleName })))
  await load()
}

async function addType() {
  if (!newType.value) return
  await settingsApi.addType({ name: newType.value, kind: 'task', isMilestone: false, isDefault: false })
  newType.value = ''
  await load()
}

async function addField() {
  if (!newField.value) return
  await settingsApi.addCustomField({ name: newField.value, fieldType: newFieldType.value as any, possibleValues: newFieldType.value === 'select' ? ['A', 'B'] : undefined })
  newField.value = ''
  await load()
}

onMounted(load)
</script>

<style scoped>
.settings-tabs { margin-top: 12px; }
.section { margin-bottom: 24px; }
.hint { color: #999; font-size: 12px; }
.add-row { display: flex; gap: 8px; align-items: center; margin-top: 10px; }
.color-dot { display: inline-block; width: 14px; height: 14px; border-radius: 50%; }
.misc-grid { display: flex; gap: 40px; }
.misc-col h3 { margin: 0 0 8px; }
.misc-item { padding: 4px 0; }
</style>
