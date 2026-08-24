---
name: openproject-replication
description: 稳定复刻 OpenProject（references/openproject，Rails + Angular）到本项目新技术栈（Vue 3 + Vite + Element Plus + Pinia + Vue Router）的分层递进方法论。当需要在现有前端里"照着 OpenProject 做某一页/某一栏/某一交互/某一功能"、或要把 OP 的 UI 结构/样式/组件稳定迁移过来时使用。核心：由外到内、先框架后细节、逐层递归、每步验收、改动最小化。触发词：复刻 OpenProject、对齐 OP、复刻 header/main-menu/sidebar/topbar、照 OP 做、OP 样式对齐、OpenProject 迁移。
---

# OpenProject 复刻方法论（Rails+Angular → Vue3+ElementPlus）

把 `references/openproject`（原版 OpenProject：Ruby on Rails 渲染壳 + Angular SPA）稳定复刻到本项目
前端（Vue 3 + Vite + Element Plus + Pinia + Vue Router）。本 skill 提供**一套固定的分层策略**，
保证每一步、每一层都正确，且循序渐进、不跳步、不返工。

> 现状：本项目已复刻了 `base.html.erb` 的外壳（`MainLayout.vue` / `OpSidebar.vue` /
> `ProjectListView.vue` 等）。本 skill 用于**继续复刻其余页面/组件/交互**，并复核已做部分是否偏离。

---

## 0. 铁律（先读，违反任何一条都算失败）

1. **只改前端，不动 OP 参考源码。** `references/openproject` 是只读参照物。
2. **不照抄实现，只照抄结构与行为。** OP 是 Rails ERB + Angular TS + SASS；我们是 Vue SFC。
   迁移的是**外层 DOM 层级、CSS 语义、交互流程、文案/结构**，不是把 `.erb`/`.ts` 逐行搬过来。
3. **由外到内，先框架后细节。** 每层先搭"空壳骨架并验收"，再递归填内部。禁止一次做完一整页。
4. **改动最小化。** 每步只动一个最小单元（一个栏 / 一个按钮 / 一个组件），改完立即验收，再进下一步。
5. **不验收不算完成。** 每层结束必须 `type-check` + `build` 通过（必要时截图/浏览器核对），才能进入下一层。
6. **先看现成，不重复造。** 技术栈固定：Element Plus 组件、`ui-ux-pro-max` 设计规范、本项目已封装的
   `OpSidebar`/`MainLayout` 等既有组件。OP 里能映射到 Element Plus 现成组件的，直接用现成的。
7. **涉及后台/接口/数据模型变动，先回写总控文档**（`港深BIM-分阶段实施方案.md` 变更记录表 + 技术路线V2），
   再改代码（见 AGENTS.md 变更管理铁律）。纯 UI 复刻不需要。

---

## 1. 总策略：三层定位 + 递归下钻

复刻任何一块 UI，先做**三层定位**，把"我在 OP 的哪个层级、要迁移到什么层级"钉死：

```
L1 外壳（Shell）   ：base.html.erb → wrapper / header / main / sidebar / content-wrapper / content / content-body
L2 组件（Component）：header 里三栏、main-menu 里各项、表格工具栏、卡片、弹窗等独立单元
L3 原子（Atom）    ：单个按钮 / 图标 / 输入框 / 徽标 / 菜单项 及其交互
```

**执行顺序固定为：**

```
第 1 步  定位最外层容器（L1）── 找出当前页面/模块对应 OP 的最外层 DOM 单元
第 2 步  先实现大的框架骨架（L1 空壳）── 只留容器、区块、间距，不填内容
第 3 步  验收骨架（build 通过 + 布局符合 OP）
第 4 步  递归下钻到 L2：逐栏/逐区块实现，每栏实现完立即验收
第 5 步  递归下钻到 L3：逐个按钮/交互实现，每实现一个验收一个
```

口诀：**先壳后肉，先整后零，每步验收，层层递进。**

---

## 2. 稳定复刻的 6 步标准流程（每块 UI 都走这套）

```
① 读 OP 参考   → 定位目标 UI 的 OP 源码（ERB / TS / SASS / HTML）
② 定层级       → 判定属于 L1/L2/L3 哪一层
③ 定容器       → 用 Grep 在 OP 源码里找最外层容器标签/class + 关键 CSS 变量
④ 映射到 Vue   → 决定用哪个既有组件/Element Plus 组件/自定义 SFC，写出对应 DOM 结构
⑤ 渐进实现     → 先空壳 → 逐栏 → 逐按钮，每步 build 验收
⑥ 复核对照     → 列出"OP vs 我们"属性差异表，逐项核对 CSS 语义/交互，全部对齐才算完
```

### 2.1 读 OP 参考时，去哪找（关键路径）

| 要找的东西 | OP 源码位置 |
|-----------|------------|
| 外层布局壳 | `references/openproject/app/views/layouts/base.html.erb` |
| 顶栏三栏 | `app/views/layouts/_top_menu*.html.erb` + `frontend/src/app/core/top-menu/` |
| 主菜单/侧边栏 | `app/views/layouts/_main_menu*.html.erb` + `frontend/src/app/core/main-menu/` + SASS（`_main_menu.sass` 等） |
| 各页面视图 | `app/views/<feature>/`（ERB）+ `frontend/src/app/features/<feature>/`（Angular 组件） |
| 设计令牌/变量 | OP SASS 里的 `var(--xxx)` 变量定义文件（design tokens） |
| 图标 | OP `op_icon "iconX icon-xxx"` 的图标语义（映射到 Element Plus `el-icon`/svg） |

> 技巧：先用 **Grep**（不要整读）在 `references/openproject` 里按 class 名 / 组件名 / 变量名定位。
> 大文件（如 SASS 汇总、bundle）只读相关片段。

### 2.2 定容器：找最外层 DOM 单元

- 在 OP 源码里找目标 UI 的**最外层包裹元素**（`<div id=...>` / `<section>` / `<nav>` / `<header>` 等）。
- 记下它的：class / id / 关键 CSS（`display`、`flex`、`gap`、`padding`、`width/height`、背景、边框）。
- 这是你要在 Vue 里实现的"容器"。**先把这个容器做对，再往里填。**

### 2.3 映射到 Vue：决定技术选型

判断顺序（铁律 6）：

1. 本项目**已有同功能组件**（如 `OpSidebar.vue`）→ 复用/扩展，不重写。
2. OP 的控件能**映射到 Element Plus**（表格→`el-table`、按钮→`el-button`、下拉→`el-dropdown`、
   弹窗→`el-dialog`、表单→`el-form`、标签页→`el-tabs`…）→ 用现成的，只对齐结构与样式。
3. 两者都没有，且是 OP 特色（如 main-menu、waffle 菜单、wizard）→ 自定义 SFC，结构照 OP，样式用
   OP 的 CSS 变量语义。

**每一处映射都要在交付说明里写清：OP 的 X 映射到我们的 Y（为什么）。**

---

## 3. 分层实现细则

### 3.1 L1 外壳层（先做）

- 对照 `base.html.erb` 的嵌套：`wrapper` → `header(op-app-header: start/center/end 三栏)` →
  `main` → `nav#main-menu` + `div#content-wrapper` → `div#content` → `div#content-body`。
- 本项目的 `MainLayout.vue` 就是这个壳。**复刻新页面时，先确认它已套在正确的壳里**，不要另起炉灶。
- 验收点：外层容器的 `display/flex/gap/padding/背景/高度` 与 OP 语义一致；三栏顶栏的占位结构在。

### 3.2 L2 组件层（逐栏递归）

按 OP 的 DOM 从左到右 / 从上到下顺序，**一次只做一个栏/区块**：

- 例：顶栏 → 先 `start`（左侧 Logo/华夫格），验收；再 `center`（居中搜索/标题），验收；再 `end`（右侧头像/帮助）。
- 例：main-menu → 先顶部容器（返回按钮+项目切换），再菜单树（分组+各项），再底部（侧栏/收窄器）。
- 每栏实现：建一个 SFC 或复用现成组件 → 填结构 → 对齐 CSS → build → 对照差异表 → 下一栏。

### 3.3 L3 原子层（逐个交互）

- 每个按钮/图标/输入/菜单项：实现**外观** → 实现**交互**（hover/选中/点击）→ 接**数据/事件**。
- 递归退出条件：该元素没有更小的"可独立验收"的子单元。

---

## 4. 差异对照表（每层验收的硬性产出）

完成每一层，必须产出一张对比表（这也是交付给用户看的依据），并**逐项核对到全绿**：

| 属性/语义 | OpenProject | 我们 | 结论 |
|-----------|------------|------|------|
| 容器/class | `#content-body` | `.project-list-content` | ✅ / ❌ 待修 |
| padding | `10px 16px 16px 16px` | `0 16px 10px 16px` | ❌ → 改 |
| overflow | `hidden` | `y:auto; x:hidden` | ✅ |
| 背景 | `var(--body-background)` | `var(--body-background,#fff)` | ✅ |
| … | | | |

规则：
- 每个**关键 CSS 属性 / 交互行为**占一行；与 OP 不一致的标 ❌ 并立即修，修到 ✅ 才进下一层。
- 表格保留在交付记录里，方便复查与追溯。

---

## 5. 交互与状态：不要只复刻"长相"

复刻不只是像素对齐，还要**行为正确**：

- **选中/展开状态**：菜单高亮、手风琴展开、标签页激活——状态存 Pinia 或组件内，与 OP 行为一致。
- **hover 反馈**：OP 的 hover 样式（如 border-left + padding 位移、变色）要复刻。
- **响应式/收窄**：OP main-menu 有"收窄/展开"resizer 与宽度记忆（localStorage）——复刻时保留。
- **键盘可达性**：按钮 `type="button"`、`aria-label`、焦点态，避免只做视觉。

---

## 6. 每步的验收命令（统一命令，铁律）

```bash
# 前端（在 frontend 目录）
npm.cmd run type-check
npm.cmd run build
```

> PowerShell 里 `npm` 脚本被 ExecutionPolicy 拦 → 用 `npm.cmd`。
> build 的 chunk 警告（>500kB）是既有提示，不影响通过，不算失败。

可选但推荐：启动前端 + 浏览器截图 / accessibility tree 对照 OP 实机，肉眼核对"看起来像"。
（若无法登录/截图，就以差异对照表 + type-check/build 为准，不要卡死在截图。）

---

## 7. 收尾与登记

- 每完成一个页面/模块：`git` 按语义提交（`fix(ui): ...` / `feat(ui): ...`），先看 `git status` 确认只暂存该模块相关文件。
- 若改动涉及**后台接口 / 数据模型 / 路由 / 角色** → 回写总控文档变更记录表 + 技术路线V2（铁律 7），
  再改代码。纯前端 UI 复刻不用。
- 在交付说明里附：实现了哪些层、映射表、差异对照表结论、验收命令结果。

---

## 8. 常见坑（复刻时必看）

1. **一次做一整页** → 违反铁律 3/4，返工成本高。必须壳→栏→原子逐层。
2. **只对齐像素，不接行为** → 页面看着像但点不了/状态不对。见第 5 节。
3. **照抄 OP 的 SASS 变量名** → OP 的 `var(--xxx)` 是它自己的令牌，若本项目没有，就映射成本项目/Element
   Plus 的令牌（如 `--el-*`），并在差异表记录映射关系。
4. **复用现成组件时改坏了全局** → 改全局样式前确认是否影响其它页面；优先用 scoped 样式 + CSS 变量。
5. **跳过验收** → 每层 build 没过就往下写，最后堆一堆错误。必须逐层绿。
6. **登录/截图卡死** → 截图只是辅助，别让它阻塞；以差异对照表 + type-check/build 为验收主依据。
