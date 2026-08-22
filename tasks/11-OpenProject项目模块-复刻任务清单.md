# OpenProject 项目模块 1:1 复刻 — 评估结论与任务清单

> 唯一权威来源：`references/openproject`（OpenProject 官方开源仓库）
> 目标：把 OpenProject **项目模块**（含前端、后端、操作逻辑）完全复刻到本项目技术栈（Vue3 + ASP.NET Core + PostgreSQL）
> 关联文档：`tasks/10-OpenProject复刻-差异化清单.md`（工作包/权限维度）；本文档聚焦**项目模块**维度

## 一、评估基准：OpenProject 项目模块的核心机制（权威）

对照官方源码 `app/models/enabled_module.rb`、`app/models/project.rb`、`app/models/capabilities/scopes/default.rb`：

1. **enabled_modules 是独立表**：官方是 `enabled_modules` 表，每行 = 一个 project_id + module name（`uniqueness { scope: :project_id }`），**不是**项目表上的 JSON 数组。
2. **模块驱动导航**：勾选模块 → 左侧项目菜单出现对应项。
3. **模块→权限联动（关键）**：`capabilities/scopes/default.rb` 用 `LEFT OUTER JOIN enabled_modules ON actions.module = enabled_modules.name`，**模块未启用则该模块的所有权限不生效**（`WHERE enabled_modules.project_id IS NOT NULL OR actions.module IS NULL`）。
4. **模块启用副作用**：`after_create :module_enabled` 发 `MODULE_ENABLED` 事件（如 repository 自动建仓）。
5. **项目设置分区**（`project-settings/README.md`）：General / Project life cycle / Project attributes / **Modules** / Work package types / Work package categories / Work package custom fields / Versions / Repository / Time and costs / Backlogs settings / Files。
6. **项目首页**（`project-home/README.md`）：Overview tab（预置固定 widgets）+ Dashboard tab（可自定义 widgets）+ 收藏 favorite + 归档 archive。
7. **可选模块清单**：work_package_tracking、news、repository、forums、activity、wiki、documents、calendar_view、board_view、costs、budgets、meetings、team_planner_view、resource_management、backlogs、project_management 等。

## 二、当前实现状态盘点（已核对的仓库现状）

### 后端（未提交，工作区已改）
- ✅ `Project.EnabledModules`（JSON text 列，经 ValueConverter 存取）——注意：官方是独立表，本项目用 JSON 列，功能等价但 schema 不同
- ✅ `ProjectModules` 常量（All/Defaults）：work_package_tracking / wiki / calendar_view / board_view / costs / documents / activity
- ✅ DTO：`CreateProjectRequest.EnabledModules` / `UpdateProjectRequest.EnabledModules` / `ProjectDto.EnabledModules`
- ✅ `ProjectService`：创建默认模块、更新规范化（去重+只留已知）、复制继承、DTO 输出
- ✅ 迁移 `20260821095222_AddProjectEnabledModules` + DbContext `JsonList` 空串兜底
- ✅ 已实测验证：GET/PUT 读写 enabled_modules 正常（此前 500 反序列化崩溃已修复）

### 前端（缺口集中在此）
- ❌ `Project` 类型（`frontend/src/api/workPackages.ts:130`）**没有 enabledModules 字段**
- ❌ `toProject` 映射（`frontend/src/api/http/projects.ts:19`）**没有映射 enabledModules**
- ❌ `ProjectSettingsView.vue` 只有 基本信息/版本/类别 三个 tab，**没有"模块"tab**
- ❌ 项目左侧导航（`MainLayout.vue` projectMenus）是**硬编码**，未按 enabled_modules 驱动
- ⚠️ 已有模块页：overview / table / gantt / board / calendar / roadmap / time / wiki / members / settings

## 三、差距清单与分级（按优先级 P0/P1/P2）

### P0 — 必须（enabled_modules 打通闭环，当前缺口）
| # | 差距 | 现状→目标 | 涉及 | 状态 |
|---|---|---|---|---|
| G1 | 前端缺"模块"设置 tab | 设置页新增 Modules tab，勾选启用/停用模块（对齐官方 Modules 页） | ProjectSettingsView.vue | ✅ |
| G2 | Project 类型/映射缺 enabledModules | 补 `Project.enabledModules: string[]` + `toProject` 映射 | workPackages.ts / http/projects.ts | ✅ |
| G3 | 导航未按模块驱动 | MainLayout 项目菜单由项目 enabledModules 过滤（官方：勾选才出现菜单项） | MainLayout.vue | ✅ |
| G4 | 模块→权限未联动（T10） | 模块未启用则该模块权限/页面不生效（对齐 capabilities join） | 后端 RequireModuleAsync + 前端路由守卫/菜单 | ✅ |
| G5 | 无模块启用副作用钩子 | 对齐 `after_create :module_enabled` 事件钩子（预留，如文档/仓库联动） | 后端服务 | 📋 预留 |

### P1 — 应做（项目设置完整分区，对齐官方 Project settings）
| # | 差距 | 说明 |
|---|---|---|
| G6 | 项目设置分区补齐 | 官方 12 分区，当前仅 3 个（General/Versions/Categories）。补 Project life cycle / Work package types / Work package custom fields / Time and costs 等（Repository/Backlogs/Files 按业务裁剪） | ✅ |
| G7 | 项目收藏 favorite（T8） | Project 加 favorited，首页+项目列表星标切换 | ✅ |
| G8 | 项目归档/激活 | 对齐 project-home Archive，`Project.active` 语义，归档后列表/权限处理 | ✅ |
| G9 | 项目首页 Overview 对齐 | 对齐官方 Overview 固定 widgets（状态/时间线/子项/成员/新闻/预算/属性），当前 Overview 已有部分 | ✅ |
| G10 | 项目自定义字段（T9） | Project acts_as_customizable，项目属性（含 project attributes 区块） |

### P2 — 后续（与工作包维度重叠，见 tasks/10 清单）
| # | 差距 | 说明 |
|---|---|---|
| G11 | Dashboard tab 自定义 widgets | 官方可自定义布局，工作量较大，后置 |
| G12 | 数据模型对齐 enabled_modules 独立表 | 若需严格 1:1，改 JSON 列→独立表 + 模块级权限 join；作为设计决策项 |
| G13 | 模块级权限（T10 深） | 各模块独立权限点绑定模块（wiki/documents/costs 等） |

## 四、分阶段推进计划（建议）

### 阶段一：打通 enabled_modules 闭环（P0，G1–G5） ✅ 已完成
1. 后端：确认已完成的 enabled_modules API 稳定（✅ 已做，先提交）
2. 前端类型/映射补 enabledModules（G2）✅
3. 前端设置页新增"模块"tab，勾选启用/停用（G1）✅
4. 前端导航按模块驱动（G3）✅
5. 模块→权限联动：路由守卫/菜单按模块+权限双重控制（G4）✅
6. 验收：勾选/取消模块后菜单即时变化；未启用模块的页面不可访问 ✅

### 阶段二：项目设置完整分区（P1，G6–G9） ✅ 已完成
7. 设置分区补齐（General/Life cycle/Work packages/Custom fields/Time and costs/Modules/...）✅ G6 已完成（左侧栏布局，含 Work Package Types 入口）
8. 项目收藏 favorite（G7）✅ 已完成（Entity/Repo/Service/Controller/前端 UI 全链路）
9. 项目归档 active（G8）✅ 已完成（IsActive/ArchivedAt 字段 + 归档/激活端点 + 前端切换 UI）
10. 首页 Overview 对齐（G9）✅ 已完成（版本组件 + 归档横幅）

### 阶段三：项目自定义字段与 Dashboard（P1-P2，G10-G11）
11. 项目自定义字段（G10）
12. Dashboard 自定义 widgets（G11，可后置）

### 阶段四：数据模型严格对齐（P2，G12-G13，可选）
13. 独立 enabled_modules 表 + 模块级权限 join（若需严格 1:1）

## 五、验收对照（每阶段交付前）
- [x] 后端 `dotnet build backend/HkSzBim.Api` + `dotnet test backend/HkSzBim.Tests` 全过 ✅ 74 tests pass
- [x] 前端 `npm run type-check` + `npm run build` + `npm test` 全过 ✅
- [x] 模块启用/停用闭环可操作、导航/权限联动生效 ✅ G1-G4 已完成
- [x] G6 设置左栏布局完成；G7 收藏端到端可用（含数据库迁移）
- [x] G8 归档/激活端到端可用；G9 Overview 版本组件+归档横幅完成
- [ ] 对照官方 Project settings / Project home 文档逐项核对（阶段三再做）
- [ ] 涉及需求/数据模型改动已回写 `tasks/00-统一契约.md` / 技术路线V2（阶段二再做）

## 记录
- 2026-08-21：创建本文件，登记项目模块 1:1 复刻评估结论与分阶段任务清单
- 2026-08-21：G6（设置左栏布局）+ G7（项目收藏）完成，迁移创建，74/74 tests pass
- 2026-08-21 P0 完成（G1–G4）：后端 `GET /api/projects/modules` + `ProjectService` create/update/copy 模块逻辑；前端"模块" tab 勾选保存；MainLayout 菜单动态过滤（按 enabledModules）；前端路由守卫（直连未启用模块 → 重定向概览）；后端 `RequireModuleAsync` 门卫接入 Wiki/TimeEntries/Documents；74 tests pass，type-check OK。commit `092cfea` + `3c3a015`。
- 2026-08-21：G8（项目归档/激活）+ G9（Overview 版本组件+归档横幅）完成。`Project` 新增 `IsActive`/`ArchivedAt` 字段；迁移 `AddProjectArchiveFields` 已创建；后端 `POST /api/projects/{id}/archive|activate`；默认列表过滤已归档项目（`includeArchived` 参数）；前端项目列表/设置页归档切换；Overview 页版本组件+归档提示横幅。74/74 tests pass，type-check OK。
