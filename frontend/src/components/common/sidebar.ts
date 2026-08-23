/**
 * 侧边栏菜单数据模型（严格复刻 OpenProject SubmenuComponent）
 *
 * 结构：SidebarGroup[] → SidebarItem[]
 * - 无 header 的 group → 顶级菜单项
 * - 有 header 的 group → 可折叠分组
 */
import type { Component } from 'vue'

export interface SidebarItem {
  /** 唯一标识（用于 selected 判断） */
  key: string
  /** 显示文本 */
  label: string
  /** Element Plus 图标名称（字符串）或组件 */
  icon?: string | Component
  /** 路由路径（点击跳转） */
  route?: string
  /** 徽章数字（0 或 undefined 不显示） */
  badge?: number
  /** 收藏星标 */
  favorited?: boolean
  /** 禁用 */
  disabled?: boolean
}

export interface SidebarGroup {
  /** 分组标题（undefined = 无标题顶级组） */
  header?: string
  /** 菜单项列表 */
  children: SidebarItem[]
}

export interface SidebarFooter {
  /** 按钮文本 */
  label: string
  /** 路由路径 */
  route: string
}
