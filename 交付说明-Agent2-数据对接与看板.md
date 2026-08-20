# 交付说明 · Agent2 数据对接 + 看板

> 范围：飞书 aPaaS 集成（订单/打款 + 工时只读）+ 看板月报（矩阵红黄绿 + SignalR 实时刷新 + ECharts 月报）
> 依据：任务书 `tasks/05-飞书集成-AgentE.md`、`tasks/07-看板月报-AgentG.md`、`tasks/00-统一契约.md`、`AGENTS.md`、`开发规范.md`

## 一、改动文件清单

### 后端（backend/）
新增：
- `Application/Common/LarkSettings.cs` — 飞书配置强类型
- `Application/DTOs/{OrderDtos,TimesheetDtos,DashboardDtos,ReportDtos}.cs` — 契约 DTO
- `Application/Dashboard/DashboardRatingRules.cs` — **红黄绿规则集中一处、可测**
- `Application/Hubs/DashboardHub.cs` — SignalR Hub
- `Application/Services/DashboardNotifier.cs` — `dashboard.updated` 推送实现
- `Application/Interfaces/{ILarkApiClient,IOrderSyncService,ITimesheetService,IDashboardService,IReportsService,IDashboardNotifier}.cs`
- `Infrastructure/Lark/LarkApiClient.cs` + `Lark/LarkFieldNames.cs` — 飞书 tenant_access_token + bitable 拉取，`Lark:Mock=true` 走 mock
- `Infrastructure/Services/{OrderSyncService,TimesheetService,DashboardService,ReportsService}.cs`
- `Infrastructure/Jobs/{OrderSyncJob,OverdueScanJob}.cs` — Hangfire 定时任务
- `Api/Controllers/{OrdersController,TimesheetsController,DashboardController,ReportsController}.cs`
- `Api/Extensions/{HangfireExtensions,RealtimeExtensions}.cs` — 供主协调合入 Program.cs

修改：
- `Application/HkSzBim.Application.csproj` — +`FrameworkReference Microsoft.AspNetCore.App`（SignalR Hub/IHubContext 走 .NET8 共享框架，离线环境可还原）
- `Infrastructure/HkSzBim.Infrastructure.csproj` — +Hangfire.AspNetCore 1.8.14、Hangfire.PostgreSql 1.20.9、Microsoft.Extensions.Http 8.0.0、FrameworkReference
- `Infrastructure/DependencyInjection.cs` — 注册服务/HttpClient/SignalR/Hangfire 存储+服务器+两个 Recurring Job
- `Api/appsettings.json` — Lark 段补齐 `ReadToken/BaseUrl/AppToken/OrderTableId/PaymentTableId` 占位
- `Tests/HkSzBim.Tests.csproj` — +Infrastructure 引用、Microsoft.EntityFrameworkCore.Sqlite 8.0.11

### 前端（frontend/）
新增：
- `src/api/dashboard.ts` — `getOverview()` + `createDashboardConnection()`（@microsoft/signalr）+ mock 分支
- `src/api/orders.ts`、`src/api/timesheets.ts`、`src/api/reports.ts`
- `src/api/__tests__/dashboard.spec.ts`
- `src/views/DashboardView.vue` — 矩阵看板 + 实时订阅刷新
- `src/views/ReportsView.vue` — ECharts 柱状（团队工时对比）/ 折线（每日完成量）

修改：
- `src/api/mock.ts` — 增加 `mockOverview/mockOrders/mockSyncOrders/mockTimesheets/createMockTimesheet/mockMonthlyReport`
- `src/router/index.ts` — `/dashboard`、`/reports` 路由指向真实页面（其余菜单仍为占位）

## 二、接口清单与验证记录

| 接口 | 鉴权 | 说明 |
|---|---|---|
| `POST /api/orders/sync` | JWT + CompanyAdmin | 飞书拉取→按 ProjectCode 关联→写/更新 OrderSync；Hangfire 每小时调用 |
| `GET /api/orders?projectCode=` | JWT | 订单/打款列表 |
| `GET/POST /api/timesheets` | JWT | 本系统工时填报（SzMember 只能查自己） |
| `GET /api/timesheets/open/lark` | 独立 `X-Lark-Token`（非 JWT） | 对飞书只读开放，无写能力 |
| `GET /api/dashboard/overview` | JWT | 总览统计 + 4 团队×N 项目矩阵（红黄绿） |
| `GET /api/reports/monthly?year=&month=` | JWT + CompanyAdmin/HkManager | 任务+工时月度聚合 |
| `WS /hubs/dashboard` | — | 事件 `dashboard.updated` |

- **幂等**：OrderCode+PhaseName 唯一索引 + 服务层先查后插/更新 → 同订单重复同步不产生重复行（`OrderSyncServiceTests` 佐证）。
- **未匹配项目**：warning 日志、镜像数据保留不丢（`SyncAsync_未匹配项目_记录警告且不丢数据` 佐证）。
- **飞书失败降级**：catch 记日志、返回结果、不抛异常、不阻塞主流程（`SyncAsync_飞书调用失败_降级不抛异常` 佐证）。
- **Mock 模式**：`Lark:Mock=true` 时 LarkApiClient 直接返回 4 条示例订单（含 1 条未匹配项目），不发网络请求。
- **只读开放接口**：`open/lark` 无 `[Authorize]`，校验 `X-Lark-Token` 与 `Lark.ReadToken` 一致，返回 401 错误体 `{error:{code,message}}` 否则。

## 三、红黄绿规则（集中在 `Application/Dashboard/DashboardRatingRules.cs`，单测佐证）

优先级：红 > 黄 > 绿。
- 绿：无逾期 且 完成率 ≥ 80%
- 黄：逾期 1-2 个，或 完成率 50-80%
- 红：逾期 > 2 个，或 完成率 < 50%
- 无任务：视为绿；完成率 = done/total×100（无任务按 100）

`DashboardRatingRulesTests`：绿/黄/红/边界（80%、50%、<50%、>2 逾期）/无任务 共 7 例全过。

## 四、构建与测试结果

### 后端
```
dotnet build backend/HkSzBim.Api
0 个警告，0 个错误，已成功生成
dotnet test backend/HkSzBim.Tests
已通过！- 失败: 0，通过: 15，已跳过: 0，总计: 15
```

### 前端
```
npm run type-check   → 通过（vue-tsc --noEmit）
npm run build        → 通过（vue-tsc -b && vite build；echarts 大 chunk 警告为既有现象，非错误）
npm test             → Test Files 2 passed，Tests 7 passed
```

## 五、需主协调合入的内容

1. **Program.cs**：在 `app.MapControllers();` 之后追加两行（扩展方法在 `HkSzBim.Api/Extensions/`）：
   ```csharp
   app.UseHangfireDashboardWithAuth();   // /hangfire 仅 CompanyAdmin 可见
   app.MapDashboardHub();                // /hubs/dashboard
   ```
   Hangfire 存储/服务器/两个 Recurring Job（`order-sync-hourly`、`overdue-scan-30min`）与 SignalR 注册已由 `AddInfrastructure` 完成，无需其他注册。
2. **vite.config.ts** `server.proxy` 增加 `/hubs` 代理（SignalR 前端联调用，本地走 mock 可暂不配）：
   ```ts
   '/hubs': { target: 'http://localhost:5162', changeOrigin: true }
   ```
3. **appsettings.json** 联调前填写 Lark 段真实凭证：`AppId/AppSecret/AppToken/OrderTableId/PaymentTableId`；`ReadToken` 建议更换为强令牌。
4. 未改动实体/契约路由/Program.cs；无契约变更，无需回写统一契约。

## 六、与 Agent1 的联调点
- 任务状态变更推送：Agent1 的 Task 服务在状态变更后调用 `IDashboardNotifier.NotifyDashboardUpdatedAsync(new DashboardUpdatePayload { Reason="task-status", ProjectCodes=[...] })` 即触发前端看板刷新。
- 本周完成口径：契约 `TaskItem` 无完成时间字段，当前按「SlaDeadline 落在近 7 天且已完成」近似统计；若 Agent1 增加 `CompletedAt`，DashboardService 切换为按完成时间口径（届时按变更管理流程回写契约再改码）。