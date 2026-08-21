<template>
  <div class="wiki">
    <div class="sidebar">
      <div class="wiki-title">页面</div>
      <div v-for="p in pages" :key="p.id" class="page-item" :class="{ active: p.id === currentId }" @click="openPage(p)">
        {{ p.title }}
      </div>
      <el-button size="small" type="primary" class="new-btn" @click="newPage">
        <el-icon style="margin-right: 3px"><Plus /></el-icon>新建页面
      </el-button>
    </div>
    <div class="editor">
      <template v-if="editing">
        <el-input v-model="editTitle" placeholder="页面标题" class="edit-title" />
        <div class="edit-tabs">
          <el-radio-group v-model="editMode" size="small">
            <el-radio-button value="write">编辑</el-radio-button>
            <el-radio-button value="preview">预览</el-radio-button>
          </el-radio-group>
        </div>
        <el-input v-if="editMode === 'write'" v-model="editContent" type="textarea" :rows="14" placeholder="支持 Markdown 语法（# 标题 / - 列表 / **加粗** / ```代码```）" />
        <div v-else class="preview markdown-body" v-html="renderMarkdown(editContent)"></div>
        <div class="actions">
          <el-button type="primary" @click="save">保存</el-button>
          <el-button @click="editing = false">取消</el-button>
        </div>
      </template>
      <template v-else-if="current">
        <div class="page-head">
          <h2>{{ current.title }}</h2>
          <el-button size="small" @click="startEdit">
            <el-icon style="margin-right: 3px"><Edit /></el-icon>编辑
          </el-button>
        </div>
        <div class="page-content markdown-body" v-html="renderMarkdown(current.content)"></div>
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
const editMode = ref<'write' | 'preview'>('write')
const editTitle = ref('')
const editContent = ref('')

// 极简 Markdown 渲染（避免引入额外依赖，覆盖常用语法）
function renderMarkdown(src: string): string {
  if (!src) return ''
  let html = src
    .replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;')
  // 代码块
  html = html.replace(/```([\s\S]*?)```/g, (_m, code: string) => `<pre><code>${code.trim()}</code></pre>`)
  // 行内代码
  html = html.replace(/`([^`]+)`/g, '<code>$1</code>')
  // 标题
  html = html.replace(/^### (.*)$/gm, '<h3>$1</h3>')
  html = html.replace(/^## (.*)$/gm, '<h2>$1</h2>')
  html = html.replace(/^# (.*)$/gm, '<h1>$1</h1>')
  // 列表（行级）
  const listItems = html.match(/^- (.*)$/gm) || []
  if (listItems.length) {
    const ul = `<ul>${listItems.map((li: string) => `<li>${li.replace(/^- /, '')}</li>`).join('')}</ul>`
    listItems.forEach((li) => { html = html.replace(li, '') })
    html = `${html.trim()}\n${ul}`
  }
  // 粗体 / 斜体
  html = html.replace(/\*\*([^*]+)\*\*/g, '<strong>$1</strong>')
  html = html.replace(/\*([^*]+)\*/g, '<em>$1</em>')
  // 段落
  html = html.replace(/\n{2,}/g, '</p><p>')
  html = html.replace(/\s*\n(?!<)/g, '<br>')
  if (!/^<p/.test(html) && !/^<h[1-3]/.test(html) && !/^<ul/.test(html) && !/^<pre/.test(html)) {
    html = `<p>${html}</p>`
  }
  return html
}

async function load() {
  pages.value = await workPackageApi.listWikiPages(props.projectId)
  if (!currentId.value && pages.value.length) openPage(pages.value[0])
}

function openPage(p: any) {
  currentId.value = p.id
  current.value = p
  editing.value = false
  editMode.value = 'write'
}

function newPage() {
  editing.value = true
  current.value = null
  currentId.value = null
  editTitle.value = ''
  editContent.value = ''
  editMode.value = 'write'
}

function startEdit() {
  editing.value = true
  editTitle.value = current.value.title
  editContent.value = current.value.content
  editMode.value = 'write'
}

async function save() {
  if (!editTitle.value.trim()) return
  const saved = await workPackageApi.saveWikiPage(props.projectId, editTitle.value, editContent.value, currentId.value ?? undefined, '2')
  editing.value = false
  await load()
  if (saved.id !== currentId.value) openPage(saved)
}

onMounted(load)
</script>

<style scoped>
.wiki { display: flex; gap: 16px; min-height: 500px; }
.sidebar { width: 180px; flex-shrink: 0; border-right: 1px solid var(--op-border); padding-right: 12px; }
.wiki-title { font-weight: 600; margin-bottom: 8px; }
.page-item { padding: 6px 8px; border-radius: 4px; cursor: pointer; font-size: 13px; }
.page-item:hover { background: var(--op-bg-muted); }
.page-item.active { background: var(--op-main-light); color: var(--op-main-dark); }
.new-btn { margin-top: 8px; }
.editor { flex: 1; min-width: 0; }
.edit-title { margin-bottom: 8px; }
.edit-tabs { margin-bottom: 8px; }
.actions { margin-top: 8px; }
.page-head { display: flex; justify-content: space-between; align-items: center; }
.page-content { color: var(--op-text); }
.page-version { color: var(--op-gray-3); font-size: 12px; margin-top: 16px; }
.preview { border: 1px solid var(--op-border); border-radius: 4px; padding: 12px; min-height: 200px; background: #fff; }
.markdown-body { line-height: 1.6; }
.markdown-body h1 { font-size: 20px; }
.markdown-body h2 { font-size: 17px; margin: 14px 0 8px; }
.markdown-body h3 { font-size: 15px; }
.markdown-body ul { padding-left: 20px; }
.markdown-body code { background: var(--op-gray-6); padding: 1px 4px; border-radius: 3px; font-size: 12px; }
.markdown-body pre { background: var(--op-gray-6); padding: 10px; border-radius: 4px; overflow-x: auto; }
.markdown-body pre code { background: transparent; padding: 0; }
</style>