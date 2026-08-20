# 任务书 · Agent E：飞书 aPaaS 集成（订单/打款 + 工时只读）

## 目标
实现与飞书 aPaaS 的数据对接：① 订单/每期打款任务项从飞书**只读拉取**进本系统；② 工时**本系统权威**，对飞书开放只读接口。用 Hangfire 定时增量同步。

## 必读（先读再动手）
- `tasks/00-统一契约.md`（OrderSync/Timesheet 实体/路由/响应格式）
- `AGENTS.md`（铁律：飞书 aPaaS 必接订单/工时，不接 IM/审批/免登）
- 依赖 Agent A 实体

## 你的范围
1. **飞书开放平台对接**：Infrastructure 新增 `LarkApiClient`，封装：获取 tenant_access_token（app_id/app_secret 从 appsettings 读，占位符+注释）；按 app 凭证调用飞书 aPaaS 数据 API（订单表/打款任务项表/工时表）。飞书 API 调用封装成独立类，便于隔离替换。
2. **订单/打款拉取（飞书→本系统）**：
   - `POST /api/orders/sync`（内部，Hangfire 调）：拉取飞书订单与每期打款任务项 → 按 `ProjectCode` 关联本系统项目 → 写/更新 `OrderSync`（增量：用 SyncedAt 或飞书更新时间戳做游标，只同步变更）。
   - `GET /api/orders?projectCode=`：订单/打款列表（前端甲方门户与仪表盘用）。
3. **工时开放只读（本系统→飞书）**：
   - `GET /api/timesheets/open/lark`：对飞书暴露只读接口——按日期范围返回工时明细（userId/项目/任务/日期/小时）。**该接口只读，无任何写能力**；用独立鉴权（飞书侧 token 或 App 签名），不用 JWT 即可。
   - 提供工时填报基础：`GET/POST /api/timesheets`（普通 JWT 鉴权，供本系统页面填报；前端由 Agent F/G 实现，你保证接口）。
4. **Hangfire 调度**：注册两个 Recurring Job：订单同步（每小时）、工时开放接口不涉及定时（可选：每日快照校验）。Hangfire Dashboard 仅 CompanyAdmin 可见（放 `/hangfire`）。

## 技术要点
- 只做数据对接：订单、打款、工时三个数据面；**不接飞书 IM/审批/免登**。
- 关联键：`OrderSync.ProjectCode = Project.Code`（项目编号），同步时未匹配的项目记录为警告日志，不丢数据。
- 幂等：同一订单/期次重复同步不产生重复行（以 OrderCode+PhaseName 唯一）。
- 飞书 API 失败必须降级：记日志、保留上次同步数据，不让同步阻塞主流程。

## 边界（明确不做）
- 不做飞书免登/IM/审批（铁律）。
- 不做财务核算逻辑（飞书侧负责，本系统只同步与展示）。
- 不改契约实体字段。

## 验收标准
- [ ] `dotnet build` 零错误。
- [ ] 用占位凭证配置后启动不崩；有 mock 模式的飞书响应可跑通同步（无真凭证时提供 `LarkApiClientMock` 或开关 `Lark:Mock=true`）。
- [ ] 同订单重复同步不产生重复行；未匹配项目记录警告日志。
- [ ] `GET /api/timesheets/open/lark` 只读、独立鉴权生效。
- [ ] Hangfire 两个任务注册成功、Dashboard 权限限制生效。

## 交付物
- LarkApiClient（+ mock 开关）、OrderSyncService、TimesheetController、Hangfire Job 注册
- appsettings.json 的 Lark 段（占位符）
- 交付说明：mock 模式同步验证记录、重复同步幂等测试、只读接口鉴权验证