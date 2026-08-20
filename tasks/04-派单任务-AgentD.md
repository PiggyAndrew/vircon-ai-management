# 任务书 · Agent D：派单与任务（Task + SLA + 状态机）

## 目标
实现任务全生命周期：创建任务（带标准工时 + SLA）、指派执行人、状态流转、逾期升级判断，以及"齐备度<95% 禁派单"的门禁校验。

## 必读（先读再动手）
- `tasks/00-统一契约.md`（TaskItem 实体/路由/响应格式）
- `AGENTS.md`（铁律）
- 依赖 Agent A 实体；调用 Agent C 的齐备度（走契约，C 未就绪时接口先写、联调前对齐）

## 你的范围
1. **任务 CRUD**：`GET /api/tasks`（支持 ?projectId=&assigneeId=&status= 筛选）、`POST /api/tasks`、`GET/PUT /api/tasks/{id}`。
2. **门禁**：`POST /api/tasks` 创建时调用齐备度服务——`readiness < 95` → 拒绝创建，返回契约错误体 `{error:{code:409,message:"资料齐备度未达95%，禁止派单"}}`。创建时把 `DocReadinessGateOk` 置为当时是否通过。
3. **指派**：`POST /api/tasks/{id}/assign` body `{ assigneeId }`：校验用户存在且有权限（深圳团队角色），记录指派人与时间；前端可展示"任务卡"。
4. **状态机**：`POST /api/tasks/{id}/status` body `{ status }`，合法流转：Todo→InProgress→Review→Done，任何状态→Blocked→(返回原状态)；非法流转返回 400。`IsOverdue` 计算逻辑按契约（SlaDeadline<now && 未 Done）。
5. **任务卡视图**：`GET /api/tasks/{id}` 返回聚合：任务字段 + 执行人信息 + 项目 Code/Name + 齐备度当时值 + isOverdue。做成任务卡所需的结构。
6. **SLA 逾期扫描**：Hangfire 每 15 分钟扫一次 `SlaDeadline<now && 未Done` 的任务，写入逾期标记/审计日志（前端看板用）。

## 技术要点
- 状态枚举与校验规则集中放 `Domain/Enums` + `Application/TaskStateMachine`，禁止散落 if-else。
- 派单基础版=人工指派即可（算法派单属中轨 P3 的"智能派单"，本期不做）。
- 调用 Agent C 齐备度走接口或共享 `IGateService`，以契约定义为准，不各写一套。

## 边界（明确不做）
- 不做智能派单算法（技能匹配/负荷——P3）。
- 不做看板页面（Agent F/G）。
- 不改契约实体字段。

## 验收标准
- [ ] `dotnet build` 零错误。
- [ ] 齐备度 <95 的项目创建任务被拒（409 + 中文提示）。
- [ ] 指派成功返回任务卡结构；非法状态流转返回 400。
- [ ] 逾期任务被 Hangfire 扫描标记。
- [ ] 任务列表支持三类筛选。

## 交付物
- TaskController、TaskService、TaskStateMachine、逾期扫描 Hangfire Job
- 交付说明：创建/指派/流转的验证记录、逾期扫描日志样例