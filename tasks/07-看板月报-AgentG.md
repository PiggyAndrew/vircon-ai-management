# 任务书 · Agent G：进度看板 + 实时刷新 + 月报

## 目标
实现全周期进度看板（任务红黄绿 + 4 团队×N 项目矩阵视图）、SignalR 实时推送、ECharts 月报自动生成。**最后一个开始，依赖 Agent D 的任务接口与 Agent F 的前端。**

## 必读（先读再动手）
- `tasks/00-统一契约.md`（路由/响应格式/实体）
- `AGENTS.md`（铁律）
- 依赖：Agent D 的任务状态机（后端聚合）、Agent F 的前端布局（页面挂进框架）

## 你的范围
1. **看板聚合接口** `GET /api/dashboard/overview`：
   - 总览：任务总数、进行中、逾期、本周完成（按角色过滤可见范围）。
   - **矩阵视图数据**：4 团队（HK/SZ 结对）× N 项目 → 每格返回：任务数、完成率、逾期数、红黄绿评级（绿：无逾期且完成率≥80%；黄：有逾期≤2 或完成率 50-80%；红：逾期>2 或完成率<50%）。
   - 红黄绿计算规则放 `Application/Dashboard/DashboardService`，规则集中不散落。
2. **SignalR 实时推送**：Hub `/hubs/dashboard`。任务状态变更、逾期扫描命中时，向相关连接推送 `dashboard.updated`（不推送全量，只推"变更了哪个项目/团队"，前端拉增量或整表）。用现成的 `Microsoft.AspNetCore.SignalR`。
3. **月报自动生成**：`GET /api/reports/monthly?year=&month=`：从任务+工时聚合出月度数据（完成量、工时实际 vs 标准、逾期、按团队拆分），前端用 ECharts 渲染图表页（`src/views/ReportsView.vue`）。数据聚合在 `Application/Reports`。
4. **前端看板页**：`src/views/DashboardView.vue`——接 overview 接口渲染矩阵；SignalR 客户端接收 `dashboard.updated` 后刷新。报表页 `ReportsView.vue` 用 ECharts 柱状/折线图。

## 技术要点
- SignalR 客户端用现成 `@microsoft/signalr`，不手写长轮询。
- 红黄绿评级规则必须与契约一致、可测试（写单元测试：绿/黄/红各一例）。
- 月报数据全部来自聚合查询（EF 分组统计），不在前端二次计算。

## 边界（明确不做）
- 不做资源仪表盘 7 指标（属 P2 中轨，本阶段只做任务看板）。
- 不做智能派单算法。
- 不改契约实体与路由；若需新路由，先改契约再实现。

## 验收标准
- [ ] `dotnet build` 零错误；`npm run build` 零错误。
- [ ] overview 返回矩阵数据 + 红黄绿评级符合规则（有单测佐证）。
- [ ] SignalR：改任务状态后订阅端收到 `dashboard.updated`。
- [ ] 月报接口返回当月聚合；前端图表渲染正常。

## 交付物
- DashboardService + DashboardController + DashboardHub + ReportsService + MonthlyReportController
- DashboardView.vue / ReportsView.vue
- 红黄绿规则单元测试 + 交付说明（构建结果、SignalR 验证、月报样例数据）