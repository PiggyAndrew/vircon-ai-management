<template>
  <div class="wiki">
    <div class="sidebar">
      <div class="wiki-title">页面</div>
      <div v-for="p in pages" :key="p.id" class="page-item" :class="{ active: p.id === currentId }" @click="openPage(p)">
        {{ p.title }}
      </div>
      <el-button size="small" type="primary" class="new-btn" @click="newPage">新建页面</el-button>
    </div>
    <div class="editor">
      <template v-if="editing">
        <el-input v-model="editTitle" placeholder="页面标题" class="edit-title" />
        <el-input v-model="editContent" type="textarea" :rows="14" placeholder="支持 Markdown 语法" />
        <div class="actions">
          <el-button type="primary" @click="save">保存</el-button>
          <el-button @click="editing = false">取消</el-button>
        </div>
      </template>
      <template v-else-if="current">
        <div class="page-head">
          <h2>{{ current.title }}</h2>
          <el-button size="small" @click="startEdit">编辑</el-button>
        </div>
        <div class="page-content">{{ current.content }}</div>
        <div class="page-version">版本 v{{ current.version }} · 更新于 {{ current.updatedAt?.slice(0, 16).replace('T', ' ') }}</div>
      </template>
      <el-empty v-else description="选择或新建一个 Wiki 页面" />
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { workPackageApi } from '../../../api'

const props = defineProps<{ projectId: number }>()

const pages = ref<any[]>([])
const currentId = ref<number | null>(null)
const current = ref<any>(null)
const editing = ref(false)
const editTitle = ref('')
const editContent = ref('')

async function load() {
  pages.value = await workPackageApi.listWikiPages(props.projectId)
  if (!currentId.value && pages.value.length) openPage(pages.value[0])
}

function openPage(p: any) {
  currentId.value = p.id
  current.value = p
  editing.value = false
}

function newPage() {
  editing.value = true
  current.value = null
  currentId.value = null
  editTitle.value = ''
  editContent.value = ''
}

function startEdit() {
  editing.value = true
  editTitle.value = current.value.title
  editContent.value = current.value.content
}

async function save() {
  const saved = await workPackageApi.saveWikiPage(props.projectId, editTitle.value, editContent.value, currentId.value ?? undefined, '2')
  editing.value = false
  await load()
  if (saved.id !== currentId.value) openPage(saved)
}

onMounted(load)
</script>

<style scoped>
.wiki { display: flex; gap: 16px; height: 500px; }
.sidebar { width: 180px; flex-shrink: 0; border-right: 1px solid #eee; padding-right: 12px; }
.wiki-title { font-weight: 600; margin-bottom: 8px; }
.page-item { padding: 6px 8px; border-radius: 4px; cursor: pointer; }
.page-item:hover { background: #f5f7fa; }
.page-item.active { background: #ecf5ff; color: #409eff; }
.new-btn { margin-top: 8px; }
.editor { flex: 1; }
.edit-title { margin-bottom: 8px; }
.actions { margin-top: 8px; }
.page-head { display: flex; justify-content: space-between; align-items: center; }
.page-content { white-space: pre-wrap; color: #333; }
.page-version { color: #999; font-size: 12px; margin-top: 16px; }
</style>
