<template>
  <nav class="op-sidebar" data-test-selector="op-sidebar">
    <!-- 无标题组：顶级菜单项 -->
    <ul v-if="topLevelItems.length" class="op-sidebar--items">
      <li v-for="item in topLevelItems" :key="item.key" class="op-sidebar--item">
        <component
          :is="item.route ? resolveRouterLink(item.route) : 'span'"
          v-bind="item.route ? { to: item.route } : {}"
          class="op-sidebar--item-action"
          :class="{ selected: isSelected(item), disabled: item.disabled }"
          @click="!item.route && $emit('select', item.key)"
        >
          <el-icon v-if="item.icon" class="op-sidebar--item-icon"><component :is="item.icon" /></el-icon>
          <span class="op-sidebar--item-title">{{ item.label }}</span>
          <el-icon v-if="item.favorited" class="op-sidebar--item-star"><StarFilled /></el-icon>
          <el-badge v-if="item.badge && item.badge > 0" :value="item.badge" :max="99" class="op-sidebar--item-badge" />
        </component>
      </li>
    </ul>

    <!-- 有标题组：可折叠分组 -->
    <div v-for="group in nestedGroups" :key="group.header" class="op-sidebar--group">
      <button class="op-sidebar--group-title" type="button" @click="toggleGroup(group.header!)">
        {{ group.header }}
        <el-icon class="op-sidebar--group-arrow" :class="{ collapsed: collapsedGroups.has(group.header!) }">
          <ArrowUp />
        </el-icon>
      </button>
      <ul v-show="!collapsedGroups.has(group.header!)" class="op-sidebar--items nested">
        <li v-for="item in group.children" :key="item.key" class="op-sidebar--item">
          <component
            :is="item.route ? resolveRouterLink(item.route) : 'span'"
            v-bind="item.route ? { to: item.route } : {}"
            class="op-sidebar--item-action"
            :class="{ selected: isSelected(item), disabled: item.disabled }"
            @click="!item.route && $emit('select', item.key)"
          >
            <el-icon v-if="item.icon" class="op-sidebar--item-icon"><component :is="item.icon" /></el-icon>
            <span class="op-sidebar--item-title">{{ item.label }}</span>
            <el-icon v-if="item.favorited" class="op-sidebar--item-star"><StarFilled /></el-icon>
            <el-badge v-if="item.badge && item.badge > 0" :value="item.badge" :max="99" class="op-sidebar--item-badge" />
          </component>
        </li>
      </ul>
    </div>
  </nav>
</template>

<script setup lang="ts">
import { ref, computed, markRaw } from 'vue'
import { RouterLink } from 'vue-router'
import type { SidebarGroup, SidebarItem } from './sidebar'

const props = defineProps<{
  /** 菜单分组数据 */
  groups: SidebarGroup[]
  /** 当前选中项的 key（由父组件根据路由计算） */
  selectedKey?: string
}>()

defineEmits<{
  (e: 'select', key: string): void
}>()

const collapsedGroups = ref<Set<string>>(new Set())

const topLevelItems = computed(() =>
  props.groups
    .filter((g) => !g.header)
    .flatMap((g) => g.children)
)

const nestedGroups = computed(() =>
  props.groups.filter((g) => g.header && g.children.length > 0)
)

function isSelected(item: SidebarItem): boolean {
  if (props.selectedKey !== undefined) return item.key === props.selectedKey
  return false
}

function toggleGroup(header: string) {
  if (collapsedGroups.value.has(header)) collapsedGroups.value.delete(header)
  else collapsedGroups.value.add(header)
}

/** 动态生成 RouterLink 组件（避免 template 中无法直接使用） */
function resolveRouterLink(_route: string) {
  return markRaw(RouterLink)
}
</script>

<style scoped>
.op-sidebar { width: 220px; flex-shrink: 0; padding: 16px 0; border-right: 1px solid var(--op-border); background: var(--op-bg-main); overflow-y: auto; }

.op-sidebar--items { list-style: none; margin: 0; padding: 0; }
.op-sidebar--items.nested { margin-bottom: 8px; }

.op-sidebar--item { margin: 0; }

.op-sidebar--item-action {
  display: flex;
  align-items: center;
  gap: 8px;
  padding: 7px 20px;
  font-size: 14px;
  color: var(--op-gray-2);
  text-decoration: none;
  cursor: pointer;
  transition: background .12s, color .12s;
  border: none;
  background: none;
  width: 100%;
  text-align: left;
}
.op-sidebar--item-action:hover { background: var(--op-main-lighter); color: var(--op-main); }
.op-sidebar--item-action.selected { background: var(--op-main-light); color: var(--op-main-dark); font-weight: 600; border-right: 3px solid var(--op-main); }
.op-sidebar--item-action.disabled { opacity: .4; pointer-events: none; }

.op-sidebar--item-icon { font-size: 16px; flex-shrink: 0; }
.op-sidebar--item-title { flex: 1; min-width: 0; overflow: hidden; text-overflow: ellipsis; white-space: nowrap; }
.op-sidebar--item-star { color: #f5c518; font-size: 12px; flex-shrink: 0; }
.op-sidebar--item-badge { margin-left: auto; }

.op-sidebar--group { margin-bottom: 4px; }
.op-sidebar--group-title {
  display: flex;
  align-items: center;
  justify-content: space-between;
  width: 100%;
  padding: 6px 20px;
  font-size: 12px;
  font-weight: 600;
  color: var(--op-gray-3);
  text-transform: uppercase;
  letter-spacing: .5px;
  cursor: pointer;
  border: none;
  background: none;
}
.op-sidebar--group-title:hover { color: var(--op-gray-2); }
.op-sidebar--group-arrow { font-size: 12px; transition: transform .2s; }
.op-sidebar--group-arrow.collapsed { transform: rotate(180deg); }
</style>
