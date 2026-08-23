<template>
  <div class="op-submenu" data-test-selector="op-submenu">
    <!-- 搜索栏（复刻 .op-submenu--search，sticky at top） -->
    <div v-if="searchable" class="op-submenu--search">
      <div class="op-submenu--search-input-wrapper">
        <el-icon class="op-submenu--search-icon"><Search /></el-icon>
        <input
          v-model="filterText"
          class="op-submenu--search-input"
          type="text"
          placeholder="按名称搜索"
          aria-label="搜索"
        />
      </div>
      <div v-if="filterText && filteredCount === 0" class="op-submenu--search-no-results">
        没有找到结果
      </div>
    </div>

    <!-- 主体（复刻 .op-submenu--body，flex-grow + overflow auto） -->
    <div class="op-submenu--body">
      <!-- 顶级菜单项（无 header 的 group → .op-submenu--items） -->
      <ul v-if="topLevelItems.length" class="op-submenu--items">
        <li
          v-for="item in topLevelItems"
          :key="item.key"
          class="op-submenu--item"
        >
          <component
            :is="item.route ? resolveRouterLink(item.route) : 'span'"
            v-bind="item.route ? { to: item.route } : {}"
            class="op-submenu--item-action"
            :class="{
              'op-submenu--item-action_active': isSelected(item),
              'op-submenu--item-action_with_icon': !!item.icon,
              'op-submenu--item-action_disabled': item.disabled
            }"
            @click="!item.route && $emit('select', item.key)"
          >
            <el-icon v-if="item.icon" class="op-submenu--item-icon">
              <component :is="item.icon" />
            </el-icon>
            <span class="op-submenu--item-title">{{ item.label }}</span>
            <el-icon v-if="item.favorited" class="op-submenu--item-mark">
              <StarFilled />
            </el-icon>
            <el-badge
              v-if="item.badge && item.badge > 0"
              :value="item.badge"
              :max="99"
              class="op-submenu--item-count"
            />
          </component>
        </li>
      </ul>

      <!-- 可折叠分组（复刻 nested_sidebar_menu_items） -->
      <div
        v-for="group in nestedGroups"
        :key="group.header"
        class="op-submenu--group"
      >
        <button
          class="op-submenu--title"
          type="button"
          @click="toggleGroup(group.header!)"
        >
          {{ group.header }}
          <span
            class="op-submenu--title-arrow"
            :class="collapsedGroups.has(group.header!) ? 'icon-arrow-down1' : 'icon-arrow-up1'"
          ></span>
        </button>

        <ul
          v-show="!collapsedGroups.has(group.header!)"
          class="op-submenu--items"
        >
          <li
            v-for="item in group.children"
            :key="item.key"
            class="op-submenu--item"
          >
            <component
              :is="item.route ? resolveRouterLink(item.route) : 'span'"
              v-bind="item.route ? { to: item.route } : {}"
              class="op-submenu--item-action"
              :class="{
                'op-submenu--item-action_active': isSelected(item),
                'op-submenu--item-action_with_icon': !!item.icon,
                'op-submenu--item-action_disabled': item.disabled
              }"
              @click="!item.route && $emit('select', item.key)"
            >
              <el-icon v-if="item.icon" class="op-submenu--item-icon">
                <component :is="item.icon" />
              </el-icon>
              <span class="op-submenu--item-title">{{ item.label }}</span>
              <el-icon v-if="item.favorited" class="op-submenu--item-mark">
                <StarFilled />
              </el-icon>
              <el-badge
                v-if="item.badge && item.badge > 0"
                :value="item.badge"
                :max="99"
                class="op-submenu--item-count"
              />
            </component>
          </li>
        </ul>
      </div>
    </div>

    <!-- 底部（复刻 .op-submenu--footer，创建按钮） -->
    <div v-if="footer" class="op-submenu--footer">
      <router-link :to="footer.route" class="op-submenu--footer-action">
        <el-icon><Plus /></el-icon>
        {{ footer.label }}
      </router-link>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, markRaw } from 'vue'
import { RouterLink } from 'vue-router'
import type { SidebarGroup, SidebarItem, SidebarFooter } from './sidebar'

const props = defineProps<{
  /** 菜单分组数据 */
  groups: SidebarGroup[]
  /** 当前选中项的 key（由父组件根据路由计算） */
  selectedKey?: string
  /** 是否显示搜索栏 */
  searchable?: boolean
  /** 底部按钮（可选） */
  footer?: SidebarFooter
}>()

defineEmits<{
  (e: 'select', key: string): void
}>()

const collapsedGroups = ref<Set<string>>(new Set())
const filterText = ref('')

/** 顶级菜单项（无 header 的 group） */
const topLevelItems = computed(() =>
  props.groups
    .filter((g) => !g.header)
    .flatMap((g) => g.children)
)

/** 可折叠分组（有 header 的 group） */
const nestedGroups = computed(() =>
  props.groups.filter((g) => g.header && g.children.length > 0)
)

/** 过滤后的项数（用于搜索无结果提示） */
const filteredCount = computed(() => {
  if (!filterText.value) return 1
  const q = filterText.value.toLowerCase()
  const allItems = [...topLevelItems.value, ...nestedGroups.value.flatMap((g) => g.children)]
  return allItems.filter((item) => item.label.toLowerCase().includes(q)).length
})

function isSelected(item: SidebarItem): boolean {
  if (props.selectedKey !== undefined) return item.key === props.selectedKey
  return false
}

function toggleGroup(header: string) {
  if (collapsedGroups.value.has(header)) collapsedGroups.value.delete(header)
  else collapsedGroups.value.add(header)
}

/** 动态生成 RouterLink 组件 */
function resolveRouterLink(_route: string) {
  return markRaw(RouterLink)
}
</script>

<style scoped>
/* ===== 根容器（复刻 OpenProject .op-submenu） ===== */
.op-submenu {
  height: 100%;
  display: flex;
  flex-direction: column;
}

/* ===== 搜索栏（复刻 .op-submenu--search） ===== */
.op-submenu--search {
  position: sticky;
  top: 0;
  z-index: 1;
  background: var(--main-menu-bg-color, #fff);
  padding: 4px 0;
  color: var(--main-menu-font-color, #333);
  display: flex;
  flex-direction: column;
  row-gap: 16px;
}

.op-submenu--search-input-wrapper {
  position: relative;
  display: flex;
  align-items: center;
}

.op-submenu--search-icon {
  position: absolute;
  left: 10px;
  color: var(--main-menu-font-color, #333);
  opacity: 0.5;
  font-size: 14px;
  pointer-events: none;
}

.op-submenu--search-input {
  width: 100%;
  height: 35px;
  padding: 0 30px 0 10px;
  border: 1px solid rgba(231, 231, 231, 0.15);
  border-radius: 3px;
  box-shadow: 1px 1px 4px rgba(0, 0, 0, 0.15);
  background-color: rgba(0, 0, 0, 0.15);
  color: var(--main-menu-font-color, #333);
  font-size: 14px;
  outline: none;
}
.op-submenu--search-input::placeholder {
  color: var(--main-menu-font-color, #333);
  opacity: 0.5;
}
.op-submenu--search-input:focus {
  border-color: var(--op-main, #1a67a3);
}

.op-submenu--search-no-results {
  padding: 15px 15px 0;
  font-size: 14px;
  color: var(--main-menu-font-color, #333);
  white-space: normal;
}

/* ===== 主体（复刻 .op-submenu--body） ===== */
.op-submenu--body {
  flex-grow: 1;
  overflow: auto;
}
.op-submenu--body:only-child {
  padding-bottom: 10px;
}

/* ===== 菜单列表（复刻 .op-submenu--items） ===== */
.op-submenu--items {
  list-style: none;
  margin: 0;
  padding: 0;
}

/* ===== 菜单项（复刻 .op-submenu--item） ===== */
.op-submenu--item {
  margin-bottom: 2px !important;
}

/* ===== 菜单链接（复刻 .op-submenu--item-action） ===== */
.op-submenu--item-action {
  display: flex;
  align-items: center;
  color: var(--main-menu-font-color, #333);
  padding: 0 12px 0 32px;
  text-decoration: none;
  cursor: pointer;
  transition: background .12s, color .12s;
  border: 1px solid transparent;
  border-radius: var(--borderRadius-medium, 4px);
  background: none;
  width: 100%;
  text-align: left;
  font-size: var(--main-menu-font-size, 14px);
  font-family: var(--body-font-family, inherit);
  font-weight: normal;
  height: var(--main-menu-item-height, 36px);
  line-height: var(--main-menu-item-height, 36px);
}
.op-submenu--item-action:hover {
  background: var(--control-transparent-bgColor-hover, rgba(0, 0, 0, 0.04));
  color: var(--main-menu-font-color, #333);
  border-style: solid;
  border-color: var(--main-menu-hover-border-color, transparent);
  border-radius: var(--borderRadius-medium, 4px);
  border-width: 1px 1px 1px 5px;
  padding-left: 8px;
}
.op-submenu--item-action_active {
  background: var(--main-menu-bg-selected-background, #175A8E);
  color: var(--main-menu-selected-font-color, #fff);
  border: 1px solid var(--main-menu-bg-selected-border, transparent);
  border-left: 5px solid var(--main-menu-bg-selected-background, #175A8E) !important;
  border-radius: var(--borderRadius-medium, 4px);
  padding-left: 8px;
}
.op-submenu--item-action_with_icon {
  padding-left: 12px;
}
.op-submenu--item-action_with_icon.op-submenu--item-action_active {
  padding-left: 8px;
}
.op-submenu--item-action_disabled {
  opacity: 0.4;
  pointer-events: none;
}

/* ===== 图标（复刻 .op-submenu--item-icon） ===== */
.op-submenu--item-icon {
  margin-right: var(--main-menu-x-spacing, 12px);
  font-size: 16px;
  flex-shrink: 0;
}

/* ===== 标题（复刻 .op-submenu--item-title） ===== */
.op-submenu--item-title {
  flex-grow: 1;
  display: inline-block;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
  line-height: var(--main-menu-item-height, 36px);
  text-decoration: none;
}

/* ===== 收藏星标（复刻 .op-submenu--item-mark） ===== */
.op-submenu--item-mark {
  color: #f5c518;
  font-size: 12px;
  flex-shrink: 0;
}

/* ===== 徽章（复刻 .op-submenu--item-count） ===== */
.op-submenu--item-count {
  margin-left: auto;
}

/* ===== 可折叠分组标题（复刻 .op-submenu--title） ===== */
.op-submenu--title {
  display: flex;
  justify-content: space-between;
  align-items: center;
  background: transparent;
  color: var(--main-menu-font-color, #333);
  border: 1px solid transparent;
  border-radius: var(--borderRadius-medium, 4px);
  padding: 8px var(--main-menu-x-spacing, 12px);
  margin-top: 12px;
  margin-bottom: 2px;
  font-size: 12px;
  cursor: pointer;
  width: 100%;
  font-weight: var(--base-text-weight-semibold, 600);
}
.op-submenu--title:hover {
  background: var(--control-transparent-bgColor-hover, rgba(0, 0, 0, 0.04));
  color: var(--main-menu-font-color, #333);
  border-color: var(--main-menu-hover-border-color, transparent);
}

/* ===== 折叠箭头 ===== */
.op-submenu--title-arrow {
  font-size: 12px;
  transition: transform 0.2s;
}
.op-submenu--title-arrow.icon-arrow-down1 {
  transform: rotate(0deg);
}
.op-submenu--title-arrow.icon-arrow-up1 {
  transform: rotate(0deg);
}

/* ===== 底部（复刻 .op-submenu--footer） ===== */
.op-submenu--footer {
  display: grid;
  text-align: center;
  padding: 1rem;
}
.op-submenu--footer-action {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  gap: 6px;
  width: 100%;
  padding: 8px 16px;
  background: var(--primary-button-color, #1F883D);
  color: var(--font-color-on-primary, #fff);
  border: none;
  border-radius: var(--borderRadius-medium, 4px);
  font-size: 14px;
  text-decoration: none;
  cursor: pointer;
  transition: background .12s;
}
.op-submenu--footer-action:hover {
  background: var(--primary-button-color--major1, #197032);
  color: var(--font-color-on-primary, #fff);
}
</style>
