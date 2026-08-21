# 港深 BIM AI 化系统 · 技术路线 V2

> 配套：《港深BIM-AI化系统方案V2.md》（业务方案）。本文只讲技术怎么落地。
> 技术栈已固定：Vue 3 + ASP.NET Core WebAPI(.NET 8) + PostgreSQL(pgvector)，绿地项目。
> **2026-08-20 重大调整：领域模型全面对齐 OpenProject 的 Work Package（工作包）通用项目管理设计，并预留"通用 AI 适配层"（每个工作流可插拔接入 AI）。详见 §四/§五/§六。**

---

## 一、总纲（一句话）

**用一套 Vue + .NET 的 Web 平台，以 OpenProject 的 Work Package（工作包）为核心领域模型，实现通用项目管理闭环（工作包/甘特图/看板/时间追踪/预算/项目组织），并为每个工作流预留通用 AI 适配层（AI 协助派单、读合同建任务与时间节点等）；先做单体、后按需拆分；每个阶段都有可演示成果。**

### 1.1 为什么对齐 OpenProject（而非自创模型）
- OpenProject 是成熟开源项目管理系统，其核心领域模型 **Work Package**（一种模型承载任务/阶段/里程碑/缺陷/功能等多类型，支持父子层级、关系、可配置工作流、自定义字段）是经过多年验证的设计。
- 我们直接**模仿其领域设计**（非复制代码），避免自创模型的"每类一张表"陷阱，让通用项目管理能力一次到位。
- 技术栈仍用 .NET8 + Vue3（见 §六评估），只借鉴其**领域建模与功能设计**。

## 二、总体架构（分层）

```
┌─────────────────────────────────────────────────────────┐
│  前端  Vue 3 + Vite + TypeScript + Element Plus          │
│  (工作包表格/甘特图/看板/日历/路线图/时间追踪/项目组织)      │
└──────────────────────────┬──────────────────────────────┘
                           │ HTTPS / JWT
┌──────────────────────────┴──────────────────────────────┐
│  后端  ASP.NET Core WebAPI (.NET 8)  单体优先、模块化分层   │
│  ┌─────────┐ ┌──────────┐ ┌──────────┐ ┌─────────────┐   │
│  │ 认证授权 │ │ 领域核心   │ │ 后台任务  │ │ 实时消息     │   │
│  │ Identity│ │ WorkPackage│ │ Hangfire │ │ SignalR     │   │
│  │ JWT/RBAC│ │ 项目/工作流│ │ 定时任务  │ │ 通知/活动流  │   │
│  └─────────┘ └──────────┘ └──────────┘ └─────────────┘   │
│  ┌─────────────────────────────────────────────────────┐ │
│  │ 通用 AI 适配层（AIAgentProvider，可插拔、每工作流可用）│ │
│  │ 派单/读合同建任务/时间节点/质检/摘要 —— 统一接口       │ │
│  └─────────────────────────────────────────────────────┘ │
└──────┬──────────────┬────────────────┬───────────────────┘
       │              │                │
┌──────┴─────┐ ┌──────┴─────┐ ┌───────┴────────┐
│ PostgreSQL │ │  MinIO     │ │  外部服务       │
│ + pgvector │ │  对象存储   │ │ LLM/OCR 云 API  │
│ 主库/检索   │ │ 图纸/附件   │ │ 邮件抓取/通知   │
│            │ │            │ │ (飞书 aPaaS 后置)│
└────────────┘ └────────────┘ └────────────────┘
```

### 2.1 通用 AI 适配层（架构重点，每工作流可接入）
设计目标：**任何业务工作流都能声明式地挂一个 AI 能力**，不改核心逻辑即可让 AI 协助完成某一步。

```
┌────────────────────────────────────────────────────────┐
│  工作流触发点（业务代码调 AIAgentProvider.RunAsync）      │
│  例：派单门禁、读合同建任务、任务摘要、质检、工期预估       │
└──────────────────────────┬─────────────────────────────┘
                           │ 统一接口
┌──────────────────────────┴─────────────────────────────┐
│  AIAgentProvider（核心抽象，唯一入口）                     │
│  - AgentName（能力名，如 "assign-dispatcher"）            │
│  - Input/Output Schema（结构化，可校验）                  │
│  - Retry/Fallback/审计日志                               │
└───────────┬──────────────────┬──────────────────────────┘
            │                  │
   ┌────────┴─────┐    ┌───────┴───────┐
   │ LLMProvider  │    │  RuleProvider │
   │ (GPT/国产模型)│    │ (规则引擎,可选)│
   │ 可换厂商      │    │ 不依赖LLM时用  │
   └──────────────┘    └───────────────┘
```

关键设计：
- **统一接口 `IAIAgentProvider`**：`RunAsync<TOutput>(AiAgentRequest<TInput>)`，输入/输出用强类型 Schema 定义，便于校验与前端提示。
- **Agent 注册表**：按 `AgentName` 注册不同能力实现（派单、合同解析、任务拆解、摘要、质检…），业务层不关心具体用哪个 LLM。
- **LLM 厂商可换**：`LLMProvider` 接口 + 配置驱动，可切 GPT/DeepSeek/通义等，敏感资料本地化。
- **兜底降级**：AI 失败时回退到规则引擎或人工，绝不阻塞主线（符合"不造轮子 + 不阻塞"铁律）。
- **安全边界**：AI 只做"建议/草稿"，关键写操作（派单确认、改状态）由人或规则最终决策，可审计。

## 三、技术栈清单（固定，防跑偏）

| 层 | 选型 | 关键点 |
|---|---|---|
| 前端 | Vue 3 + Vite + TypeScript + Element Plus | 用现成后台脚手架起步；ECharts 做报表；甘特图/看板用现成组件库（如 Frappe Gantt / 自绘或 dayjs 排期） |
| 后端 | ASP.NET Core WebAPI (.NET 8) | 单体优先；领域模型对齐 OpenProject Work Package 设计 |
| 认证 | ASP.NET Core Identity + JWT + RBAC | 角色：公司级/香港团队/深圳团队/甲方只读；账号层留飞书接口 |
| 数据库 | PostgreSQL + pgvector | 一个库搞定业务数据+全文检索+向量检索（向量预留给 AI 适配） |
| 存储 | MinIO（自托管） | 预留阿里云 OSS 迁移口（接口抽象，切换零改动） |
| 定时任务 | Hangfire | 逾期提醒、时间节点通知、AI 异步任务、月报生成 |
| 实时消息 | SignalR | 通知中心、活动流、看板实时刷新 |
| **通用 AI 适配层** | **统一 `IAIAgentProvider` 接口 + 可插拔 Agent + 可换 LLMProvider** | **每个工作流可声明式接入 AI（派单/读合同建任务/摘要/质检/工期预估）；AI 只做建议，写操作由人或规则最终决策** |
| LLM | 云 API（DeepSeek/通义/GPT 等，可换） | 仅 AI 适配层用；接入做适配层，可换厂商，敏感资料本地化 |
| 自动化/OCR | 云 OCR API（腾讯/百度）+ 邮件协议 | 不自研识别 |
| 飞书 aPaaS | 飞书开放平台 API（app 凭证） | **后置**：订单/打款只读拉取 + 工时只读供给；本期不做，只留抽象接口 |

## 四、核心数据模型（对齐 OpenProject Work Package 设计）

### 4.1 核心：WorkPackage（工作包，一种模型承载多类型）

```csharp
// 一个实体承载所有工作类型：Task任务 / Phase阶段 / Milestone里程碑 / Bug缺陷 / Feature功能 / UserStory
public class WorkPackage {
    public int Id { get; set; }
    public int ProjectId { get; set; }              // 所属项目
    public int? ParentId { get; set; }              // 父子层级（可无限嵌套，形成 WBS 树）
    public int TypeId { get; set; }                 // WorkPackageType（任务/阶段/里程碑/缺陷...）
    public string Subject { get; set; }             // 标题
    public string? Description { get; set; }        // 富文本描述
    public int StatusId { get; set; }               // 状态（走可配置 Workflow）
    public int PriorityId { get; set; }             // 优先级
    public Guid? AssigneeId { get; set; }           // 负责人
    public Guid AuthorId { get; set; }              // 创建人
    public DateTime? StartDate { get; set; }
    public DateTime? DueDate { get; set; }
    public int? DurationDays { get; set; }          // 工期
    public decimal? EstimatedHours { get; set; }    // 预估工时
    public decimal? LoggedHours { get; set; }       // 已记工时（由 TimeEntry 聚合）
    public int PercentDone { get; set; }            // 完成度 %
    public int? VersionId { get; set; }             // 版本/迭代
    public int? CategoryId { get; set; }            // 类别
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class WorkPackageType {                      // 类型：任务/阶段/里程碑/缺陷/功能/故事
    public int Id { get; set; }
    public string Name { get; set; }
    public bool IsMilestone { get; set; }           // 里程碑（无工期）
    public bool IsDefault { get; set; }
}

public class Status {                               // 状态（可配置）
    public int Id { get; set; }
    public string Name { get; set; }
    public bool IsClosed { get; set; }              // 是否终态
    public bool IsDefault { get; set; }
}

public class WorkflowTransition {                   // 可配置工作流：谁在状态A可转到状态B
    public int Id { get; set; }
    public int FromStatusId { get; set; }
    public int ToStatusId { get; set; }
    public string? RoleName { get; set; }           // 可选：限定角色
}

public class Priority { public int Id; public string Name; public int Position; }
public class Category { public int Id; public int ProjectId; public string Name; }
public class Version {                               // 版本/迭代（roadmap）
    public int Id; public int ProjectId; public string Name;
    public DateTime? StartDate; public DateTime? DueDate; public string? Description;
}

public class WorkPackageRelation {                  // 关系：前置/后置/阻塞/被阻塞/复制
    public int Id; public int FromId; public int ToId; public string RelationType;
}

public class CustomField {                          // 自定义字段定义
    public int Id; public string Name; public string FieldType;
    public string? PossibleValues;                  // 选项（JSON）
}
public class CustomValue { public int Id; public int CustomFieldId; public int? WorkPackageId; public string? Value; }

public class Journal {                              // 变更历史 + 评论（活动流/通知基础）
    public int Id; public int WorkPackageId; public Guid? UserId;
    public string Action; public string? Details; public DateTime CreatedAt;
}
public class Watcher { public int WorkPackageId; public Guid UserId; }
public class TimeEntry {                            // 时间追踪（按工作包记工时）
    public int Id; public int WorkPackageId; public Guid UserId;
    public DateTime SpentOn; public decimal Hours; public int? ActivityId; public string? Comment;
}
```

### 4.2 项目与组织

```csharp
public class Project {
    public int Id; public int? ParentId;            // 项目层级（父/子项目）
    public string Identifier { get; set; }          // 唯一标识
    public string Name { get; set; }
    public string? Description { get; set; }
    public int? StatusId { get; set; }              // ProjectStatus（准备/进行/完成/关闭）
    public DateTime? StartDate; public DateTime? DueDate;
    public bool IsTemplate { get; set; }            // 是否项目模板
    public int? LifecyclePhaseId { get; set; }      // 生命周期阶段（可选）
    public string? ClientName { get; set; }
    public DateTime CreatedAt;
}
public class ProjectMember {                        // 项目成员 + 角色（项目级权限，对齐 OpenProject Membership）
    public int Id; public int ProjectId; public Guid UserId; public List<int> RoleIds;   // 一个成员可绑定多个项目角色（Membership 多对多）
}

// 双层权限模型（对齐 OpenProject 官方：全局权限 + 项目权限；work_package/project_query 级留待后续阶段）
// ① 全局权限：不依赖具体项目，由全局角色持有，绑定到用户（管理级）
public class GlobalRole { public int Id; public string Name; public List<string> PermissionKeys; public bool IsBuiltin; }
public class UserGlobalRole { public Guid UserId; public List<int> GlobalRoleIds; }
//    全局权限点（对齐 OpenProject config/initializers/permissions.rb 的 permissible_on: :global）：
//    add_project / create_user / manage_user / view_user_email / manage_placeholder_user
//    / manage_public_project_queries / manage_roles（角色管理，OpenProject 属 admin 后台）
// ② 项目权限：在具体项目内生效，由项目角色持有，通过 ProjectMember（Membership）绑定到成员
public class Role { public int Id; public string Name; public List<string> PermissionKeys; public bool IsBuiltin; }
//    项目权限点（对齐 OpenProject 官方命名）：
//    项目组：view_project / search_project / edit_project / add_subprojects / copy_projects / archive_project
//           / manage_members / view_members / invite_members_by_email / manage_versions / manage_types
//           / manage_categories / select_project_modules / view_project_attributes / edit_project_attributes
//    工作包组：view_work_packages / add_work_packages / edit_work_packages / delete_work_packages
//            / change_work_package_status / assign_versions / manage_work_package_relations / manage_subtasks
//            / add_work_package_comments / edit_work_package_comments / edit_own_work_package_comments
//            / add_work_package_attachments / view_work_package_watchers / add_work_package_watchers
//            / delete_work_package_watchers / export_work_packages / copy_work_packages / move_work_packages
//    时间追踪组：log_time / view_time_entries
//    Wiki 组：view_wiki_pages / edit_wiki_pages / manage_wiki
//    文档组：view_documents / manage_documents
```

### 4.3 其他支撑实体
| 实体 | 说明 |
|---|---|
| Team | 香港/深圳团队 + 结对关系（前台客户界面不变） |
| User | 身份、角色、技能矩阵、可用性（TeamPlanner/资源） |
| Document | 附件/资料元数据（类型/存储引用/版本）；区别于 WorkPackage 的附件关联 |
| WikiPage | 项目知识库（WYSIWYG、版本化、可嵌入工作包列表） |
| Meeting / AgendaItem | 会议议程 + 纪要 + 行动项转工作包 |
| Notification | 通知中心（变更/逾期/@提及/站内信） |
| Activity | 活动流（项目/工作包变更时间线） |
| Budget / CostEntry | 预算信封 + 成本条目（费率 × 工时） |
| AiAgentRun | **AI 适配层审计记录**（AgentName/输入输出/耗时/结果/人工确认状态） |
| OrderSync / Timesheet（旧） | 飞书订单同步（后置）；工时迁移到 TimeEntry 体系 |

## 五、分轨技术实施路线

### 阶段 A·通用项目管理核心（本阶段，OpenProject 核心闭环）

> 目标：把系统做成可用的通用项目管理平台，对齐 OpenProject Work Package 设计。

| 周/子任务 | 任务 | 技术要点 | 验收成果 |
|---|---|---|---|
| A1 | 领域模型重构 | TaskItem→WorkPackage（多类型/父子/关系/自定义字段/优先级/版本/状态）；项目→项目层级/模板/生命周期；时间追踪 TimeEntry | 迁移后旧接口按新模型重写 |
| A2 | 可配置工作流 | Status + WorkflowTransition 可配置；后台管理界面维护 | 状态机不再硬编码 |
| A3 | 工作包多视图 | 工作包表格（可配置列/筛选/排序/分组/内联编辑）+ 甘特图（依赖/拖拽排期）+ 看板（拖拽流转）+ 日历 + 路线图 | 同一数据多视图呈现 |
| A4 | 项目组织 | 项目列表/详情/模板/成员角色/生命周期 | 项目管理页完整 |
| A5 | 时间追踪+预算 | TimeEntry 记工时 + 费率 + 成本 + 进度(%done vs 已记) | 工时/成本报表 |
| A6 | Wiki+文档 | 项目知识库 WYSIWYG + 附件 | 项目文档中心 |

### 阶段 B·协作与通知（后续）
| 任务 | 技术要点 | 验收成果 |
|---|---|---|
| 通知中心 | 变更/逾期/@提及/站内信 + 邮件；SignalR 实时 | 用户收到变更/逾期通知 |
| 活动流 | Journal 聚合为项目/工作包活动时间线 | 全历史可追溯 |
| 评论/协作 | Journal 评论 + 关注者 Watcher | 工作包下可讨论 |

### 阶段 C·AI 适配接入（通用 AI 层，可随 A/B 逐步接）
| 任务 | 技术要点 | 验收成果 |
|---|---|---|
| AI 适配层骨架 | `IAIAgentProvider` + Agent 注册表 + LLMProvider 可换 | 统一 AI 入口可调用 |
| AI 协助派单 | Agent「assign-dispatcher」：按技能/负荷建议负责人 | 派单有 AI 建议 |
| AI 读合同建任务 | Agent「contract-parser」：解析合同→生成 WorkPackage 树 + 时间节点 | 上传合同出任务清单 |
| AI 摘要/质检 | Agent「summary/qa」：任务摘要、质检建议 | 摘要/质检辅助 |
| AI 审计 | AiAgentRun 记录每次 AI 调用，写操作需人工确认 | 可审计、可回滚 |

## 六、关键技术决策（为什么这么选）

1. **单体优先，不微服务**：绿地项目 + 小团队，单体 .NET 8 模块化分层，先跑业务，接口边界清楚，未来可拆。
2. **沿用 .NET8 + Vue3，不换 Rails/Angular（对齐 OpenProject 设计但不用其技术栈）**：OpenProject 是 Rails+Angular，我们是 .NET8+Vue3，两者同属"单体 Web 后端 + SPA 前端 + PostgreSQL"，架构形态等价。OpenProject 的真正价值在其**领域建模**（Work Package 多态、可配置工作流、模块化），这些与语言无关、可跨栈复刻。换栈成本巨大（重写认证/CI/测试/前端）且无收益，故**沿用现有技术栈，仅模仿其领域设计**。
3. **Work Package 一模型多类型**：不搞"任务表/阶段表/里程碑表"各自一张表，用 WorkPackageType 区分 + 父子层级 + 关系，覆盖任务/阶段/里程碑/缺陷等，天然支持 WBS 与路线图。
4. **可配置工作流**：状态机从硬编码改为 Status + WorkflowTransition 数据表，后台可维护，适配不同团队的验收流程。
5. **一个库搞定检索 + 向量**：PostgreSQL + pgvector 同时扛业务数据、全文检索、向量检索（向量预留给 AI 适配），少维护一个 Elasticsearch。
6. **通用 AI 适配层（架构预留）**：不做"每个功能各写一段 AI 调用"，而是统一 `IAIAgentProvider` 接口 + 按 AgentName 注册能力 + 可换 LLMProvider。**任何工作流声明式接入 AI**（派单/读合同建任务/摘要/质检/工期预估）。AI 只做建议/草稿，写操作由人或规则最终决策并记入 AiAgentRun 审计，可回滚。
7. **站内信代替飞书，飞书后置**：SignalR 自研成本极低，先把通知打通；飞书订单/工时只留抽象接口，后期要接再补，不阻塞主线。
8. **不造轮子**：甘特图/看板/富文本/日历用现成组件库；只自研差异化核心（工作流配置、派单规则、AI 适配层编排）。

## 七、风险与备选

| 风险 | 应对 |
|---|---|
| 领域模型大改迁移成本 | 一次性重构 WorkPackage 模型，迁移旧 Task 数据；测试兜底 |
| LLM 成本/合规 | 用量最小化（只做建议草稿），适配层可切换厂商，敏感资料本地化 |
| AI 适配层接入工作量大 | 先做骨架 + 1-2 个 Agent（派单/合同解析）验证，其余渐进接入；AI 失败降级规则/人工 |
| 权限模型后期要接飞书 | Identity 账号体系已抽象，预留映射表 |
| 4 团队推广阻力 | 系统先给甜头（自动汇报/自动催料），考核同步改 |

## 八、里程碑总览

| 里程碑 | 时间 | 标志 |
|---|---|---|
| MA1 通用项目管理核心 | 阶段 A | WorkPackage 全模型 + 工作包表格/甘特图/看板/日历/路线图 + 项目组织 + 时间追踪/预算 + Wiki |
| MA2 协作与通知 | 阶段 B | 通知中心 + 活动流 + 评论/关注 |
| MA3 AI 适配落地 | 阶段 C | 统一 AI 层 + 派单/合同解析 Agent 可用 |
| M4 AI 质检/知识库 | 后续 | RAG + 质检引擎可用 |