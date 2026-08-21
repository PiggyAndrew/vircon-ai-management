<template>
  <div class="roles">
    <div class="layout">
      <div class="left">
        <el-button type="primary" size="small" @click="openCreate" style="margin-bottom: 8px">新建角色</el-button>
        <div v-for="r in roles" :key="r.id" class="role-item" :class="{ active: r.id === currentId }" @click="select(r)">
          <div class="rname">{{ r.name }}</div>
          <div class="rbadge">
            <el-tag v-if="r.isBuiltin" size="small" type="info">内置</el-tag>
            <el-tag v-else size="small">{{ r.permissions.length }} 项权限</el-tag>
          </div>
        </div>
      </div>

      <div class="right">
        <template v-if="current">
          <div class="head">
            <h3>{{ current.name }}</h3>
            <el-button size="small" type="primary" @click="save">保存权限</el-button>
          </div>
          <p class="desc">{{ current.description }}</p>
          <div v-for="group in groupedPermissions" :key="group.name" class="group">
            <div class="group-title">{{ group.name }}</div>
            <div class="checks">
              <el-checkbox
                v-for="p in group.perms"
                :key="p.key"
                :model-value="selectedPerms.has(p.key)"
                @change="(v: any) => toggle(p.key, v)"
              >{{ p.name }}</el-checkbox>
            </div>
          </div>
        </template>
        <el-empty v-else description="选择或新建一个角色" />
      </div>
    </div>

    <el-dialog v-model="createVisible" title="新建角色" width="380px">
      <el-form :model="form" label-width="60px">
        <el-form-item label="名称" required><el-input v-model="form.name" /></el-form-item>
        <el-form-item label="描述"><el-input v-model="form.description" /></el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="createVisible = false">取消</el-button>
        <el-button type="primary" @click="onCreate">创建</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { adminApi } from '../../api'
import type { ProjectPermissionKey } from '../../api/types'

const roles = ref<any[]>([])
const permissionDefs = ref<any[]>([])
const currentId = ref<number | null>(null)
const current = computed(() => roles.value.find((r) => r.id === currentId.value))
const selectedPerms = ref<Set<ProjectPermissionKey>>(new Set())
const createVisible = ref(false)
const form = ref<any>({})

const groups = ['项目', '工作包', '时间追踪', 'Wiki', '文档']
const groupedPermissions = computed(() =>
  groups
    .map((name) => ({ name, perms: permissionDefs.value.filter((p) => p.group === name) }))
    .filter((g) => g.perms.length > 0)
)

function select(r: any) {
  currentId.value = r.id
  selectedPerms.value = new Set(r.permissions as ProjectPermissionKey[])
}

function toggle(key: ProjectPermissionKey, v: boolean) {
  if (v) selectedPerms.value.add(key)
  else selectedPerms.value.delete(key)
}

async function save() {
  await adminApi.updateRole(currentId.value!, { permissions: [...selectedPerms.value] })
  await load()
}

function openCreate() {
  form.value = {}
  createVisible.value = true
}

async function onCreate() {
  if (!form.value.name) return
  const r = await adminApi.createRole({ name: form.value.name, description: form.value.description, permissions: [] })
  createVisible.value = false
  await load()
  select(r)
}

async function load() {
  roles.value = await adminApi.listRoles()
  permissionDefs.value = await adminApi.listPermissionDefs()
  if (currentId.value === null && roles.value.length) select(roles.value[0])
}

onMounted(load)
</script>

<style scoped>
.layout { display: flex; gap: 24px; }
.left { width: 180px; flex-shrink: 0; }
.role-item { padding: 10px; border: 1px solid #ebeef5; border-radius: 6px; margin-bottom: 6px; cursor: pointer; }
.role-item.active { border-color: #409eff; background: #ecf5ff; }
.rname { font-weight: 600; margin-bottom: 4px; }
.rbodge { }
.right { flex: 1; }
.head { display: flex; justify-content: space-between; align-items: center; }
.desc { color: #999; font-size: 12px; }
.group { margin-top: 16px; }
.group-title { font-weight: 600; margin-bottom: 8px; }
.checks { display: flex; flex-wrap: wrap; gap: 6px 16px; }
</style>
