# OpenProject 项目模块 1:1 复刻 — 差异化清单与任务项

> 参照唯一权威来源：`references/openproject`（OpenProject 官方开源仓库）
> 目标：把 OpenProject 项目模块完全复刻到现有技术栈（Vue3 + ASP.NET Core + PostgreSQL）
> 本文件作为后续开发参照，任何改动以此为准。

## 参照的官方文件（权威）
| 官方文件 | 用途 |
|---|---|
| `app/models/work_package.rb` | WorkPackage 关联/字段（assignee/responsible/watchers/has_members） |
| `app/models/member.rb` | Membership 多态（project/WorkPackage/ProjectQuery 级） |
| `lib/api/v3/work_packages/work_package_representer.rb` | WorkPackage API 完整字段清单 |
| `lib/api/v3/projects/project_representer.rb` | Project API 完整字段清单 |
| `app/models/project.rb` | Project 关联（enabled_modules/custom_fields/versions/categories...） |
| `app/seeders/common.yml` | 内置角色权限种子（Member/Reader/Project admin/全局角色） |
| `config/initializers/permissions.rb` | 全部权限点定义（global/project/work_package/project_query 四类范围） |
| `app/contracts/roles/base_contract.rb` | 角色权限可配置机制（assignable_permissions） |
| `lib/open_project/access_control.rb` | 权限/模块映射 |
| `modules/*/lib/**/engine.rb` | 各插件模块（wiki/documents/costs/budgets/meetings/...） |

## 官方核心概念（已核对结论）
1. **权限范围 4 类**：global / project / work_package / project_query（本项目当前实现了 global + project，work_package/project_query 留后续）
2. **角色权限可配置**：角色从 `assignable_permissions` 清单勾选，内置角色只是默认值
3. **负责人模型**：`assigned_to`（负责人）+ `responsible`（责任人）双层，无多 assignee；多人靠拆子任务 + watchers
4. **Membership 多态**：成员可绑定到 project / WorkPackage / ProjectQuery（实体级权限）
5. **项目模块启用**：`enabled_modules`，每个项目可开关模块（work_package_tracking/wiki/calendar_view/board_view/costs/documents...）

## 官方 WorkPackage 字段（对照 `work_package_representer.rb`）
| 官方字段 | 本项目状态 | 状态 |
|---|---|---|
| id / subject / description / type / status / priority / author / project | ✅ 已有 | 完成 |
| assignee / responsible（双层） | ✅ 已对齐 | 完成 |
| parent / version / category / watchers / relations | ✅ 已有 | 完成 |
| start_date / due_date / done_ratio / estimated_time / spent_time / created_at / updated_at | ✅ 已有 | 完成 |
| **lock_version**（乐观锁） | ❌ 缺失 | 待做 T1 |
| **schedule_manually**（手动排期） | ❌ 缺失 | 待做 T2 |
| **remaining_time** / **derived_remaining_time** | ❌ 缺失 | 待做 T3 |
| **derived_start_date / derived_due_date / derived_done_ratio / derived_estimated_time / derived_spent_time**（父级派生） | ❌ 缺失 | 待做 T4 |
| **attachments**（附件） | ❌ 缺失 | 待做 T5 |
| **custom_values**（项目级自定义字段激活） | 部分 | 待做 T6 |

## 官方 Project 字段（对照 `project_representer.rb` + `project.rb`）
| 官方字段 | 本项目状态 | 状态 |
|---|---|---|
| id / identifier / name / description / status / start_date / due_date / active / public | ✅ 已有 | 完成 |
| parent（子项目层级） | ✅ 已有 | 完成 |
| **enabled_modules**（模块启用） | ❌ 缺失 | 待做 T7 |
| **favorited**（收藏） | ❌ 缺失 | 待做 T8 |
| **自定义字段**（acts_as_customizable） | ❌ 缺失 | 待做 T9 |

## 官方模块清单（enabled_modules 可选值）
核心：`work_package_tracking`、`news`、`repository`、`forums`、`activity`、`wiki`、`documents`、`calendar_view`、`board_view`、`costs`、`budgets`、`meetings`、`team_planner_view`、`resource_management`、`backlogs`
本项目聚焦：`work_package_tracking`、`wiki`、`calendar_view`、`board_view`、`costs`（时间追踪）、`documents`

## 任务项清单（按优先级）
| # | 任务 | 说明 | 状态 |
|---|---|---|---|
| T1 | lock_version 乐观锁 | WorkPackage 加版本号，更新时校验防并发覆盖 | 待做 |
| T2 | schedule_manually 手动排期 | 甘特图手动拖拽排期标记 | 待做 |
| T3 | remaining_time 剩余工时 | estimated - spent 派生 | 待做 |
| T4 | 父级派生聚合 | 父工作包 start/due/done 由子级聚合（derived_*） | 待做 |
| T5 | 工作包附件 | Attachment 实体 + 上传接口 + 前端列表 | 待做 |
| T6 | 项目级自定义字段激活 | 项目启用哪些自定义字段 | 待做 |
| T7 | enabled_modules 模块启用 | Project 加 enabled_modules，项目设置页勾选，联动导航 | 待做 |
| T8 | 项目收藏 favorited | 项目加收藏标记 | 待做 |
| T9 | 项目自定义字段 | Project acts_as_customizable | 待做 |
| T10 | 模块级权限联动 | 模块未启用则该模块权限不生效 | 待做 |
| T11 | 项目设置分区补齐 | General/Modules/Work packages/Members 分区（对齐官方 Project settings） | 待做 |
| T12 | 工作包表格列对齐 | 官方标准列（类型图标/进度/负责人/责任人/派生列） | 待做 |
| T13 | 版本状态/进度 | Version 状态（打开/锁定/关闭）+ 进度聚合 | 待做 |
| T14 | Wiki 补全 | 多页树/版本历史/子页面（对齐官方 wiki） | 待做 |

## 已完成（此前）
- ✅ 负责人 + 责任人双层（assigned_to + responsible）
- ✅ 权限细分：work_package_assigned（被动可被分配）+ assign_work_packages（主动分配）+ member 收窄
- ✅ 项目设置页（基本信息/版本/类别）
- ✅ 项目导航加"项目设置"

## 记录
- 2026-08-21：创建本文件，登记差异化清单与任务项