# OpenProject → Vue 复刻映射参考（只读锚点）

本文件把 `references/openproject` 的**布局层级**与**本项目前端**的对应组件/页面钉死，
供 `openproject-replication` skill 复刻时对照。**只读参照，改代码不要改这里。**

## 1. 外层布局（L1）—— base.html.erb 层级映射

| OP 源码（`app/views/layouts/base.html.erb`） | 语义 | 本项目（Vue） |
|------|------|------|
| `<div id="wrapper">` | 全局包裹 | `MainLayout.vue`（布局壳） |
| `<header class="op-app-header">` 内 `start/center/end` 三栏 | 顶栏 | `MainLayout.vue` 顶栏部分（已复刻三段结构） |
| `<nav id="main-menu" class="main-menu">` > `<div id="menu-sidebar">` | 主菜单/侧边栏 | `components/common/OpSidebar.vue` |
| `#menu-sidebar` 内 `.main-menu--top-container`（返回按钮+项目切换+divider） | 侧边栏顶部 | `OpSidebar.vue` 顶部容器 |
| `#menu-sidebar` 内 主菜单树（`<ul class="menu_root">`） | 分组菜单 | `OpSidebar.vue` 菜单树 |
| `#menu-sidebar` 内 `<div id="sidebar">` | 附加侧栏 | `OpSidebar.vue` 底部 |
| `<main id="content-wrapper">` > `<div id="content">` > `<div id="content-body">` | 内容区 | 各页面根容器（如 `ProjectListView.vue` 的 `.project-list-content`） |

> 顶栏三栏：`start`=左侧（Logo/华夫格/返回）、`center`=居中（标题/搜索）、`end`=右侧（帮助/头像）。
> 本项目顶栏已严格复刻成 left/center/right 三段分离。

## 2. 项目列表页（L2/L3）—— 已复刻对照

| OP | 本项目 |
|----|--------|
| 项目列表页（Projects） | `views/projects/ProjectListView.vue` |
| 侧边栏 `<nav class="main-menu">` | 同文件内 `.main-menu` / `#menu-sidebar` |
| 全局导航菜单（华夫格/菜单项） | 同文件 `.main-menu` 内全局菜单（已加） |
| 项目状态分组 | 同文件状态分组 |
| 内容区 `#content-body` | 同文件 `.project-list-content`（已对齐 padding/overflow/背景） |
| 表格工具栏 | 同文件 `.toolbar` |

## 3. 项目详情页标签（tabs）—— 已建页面（各 tab 待逐层复刻）

| 本项目页面 | 对应 OP feature | 状态 |
|-----------|----------------|------|
| `tabs/OverviewView.vue` | 项目概览（Overview） | 已建 |
| `tabs/WorkPackageTableView.vue` | 工作包表格（Work packages） | 已建 |
| `tabs/BoardView.vue` | 看板（Board） | 已建 |
| `tabs/GanttView.vue` | 甘特图（Gantt） | 已建 |
| `tabs/CalendarView.vue` | 日历（Calendar） | 已建 |
| `tabs/MembersView.vue` | 成员（Members） | 已建 |
| `tabs/RoadmapView.vue` | 路线图（Roadmap） | 已建 |
| `tabs/TimeView.vue` | 工时（Time & cost） | 已建 |
| `tabs/WikiView.vue` | 百科（Wiki） | 已建 |
| `tabs/ProjectSettingsView.vue` | 项目设置（Settings） | 已建 |

> 这些 tab 的**壳已建**，是否已按本 skill 分层对齐 OP 交互/样式需逐页复核。

## 4. 常用 OP 源码定位路径

- 外层壳：`references/openproject/app/views/layouts/base.html.erb`
- 顶栏 partial：`references/openproject/app/views/layouts/_top_menu*.html.erb`
- 主菜单 partial：`references/openproject/app/views/layouts/_main_menu*.html.erb`
- 主菜单/顶栏 Angular 组件：`frontend/src/app/core/main-menu/`、`frontend/src/app/core/top-menu/`
- 各功能页：`app/views/<feature>/`（ERB）+ `frontend/src/app/features/<feature>/`（Angular）
- 样式：OP 用 SASS + CSS 变量（`var(--xxx)`），在对应 `.sass`/`.scss` 文件里；Grep 定位，勿整读大文件。

## 5. 技术选型映射建议（OP 控件 → 本项目）

| OP 概念 | 本项目/Element Plus 映射 |
|--------|------------------------|
| 表格 | `el-table` |
| 按钮 | `el-button` |
| 下拉菜单 | `el-dropdown` |
| 弹窗/抽屉 | `el-dialog` / `el-drawer` |
| 表单 | `el-form` |
| 标签页 | `el-tabs` |
| 输入/选择 | `el-input` / `el-select` |
| 图标 | `el-icon` + svg（OP `icon3 icon-xxx` 语义映射） |
| 菜单/侧边栏（OP 特色） | 自定义 SFC（`OpSidebar.vue`），样式语义照 OP |
