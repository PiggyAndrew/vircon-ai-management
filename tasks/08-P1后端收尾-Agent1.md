# 任务书 · Agent1（下一轮）：P1 收尾·后端补齐

## 目标
补齐 P1 快轨遗留的后端缺口，让前端业务页面有真实接口可联调：新增项目 CRUD 接口、MinIO 容器接入与资料上传端到端验证、验收现有接口。

## 必读（先读再动手）
- `tasks/00-统一契约.md`（路由/实体/响应格式，最高约束）
- `AGENTS.md`（铁律）
- `开发规范.md`（代码/测试/发布标准）
- 上一轮交付：主协调已完成并合并进 master（`772c355`），后端 4 层结构 + JWT + Hangfire + SignalR 已就绪

## 当前后端现状（已交付）
- 认证：login/register/me ✅
- 资料：upload/list/readiness + GateService ✅（`DocumentsController`）
- 任务：CRUD/assign/status/任务卡聚合 ✅（`TasksController`）
- 飞书：订单同步/工时/只读 ✅（`OrdersController`/`TimesheetsController`）
- 看板/月报：overview/reports + SignalR ✅（`DashboardController`/`ReportsController`）
- 已有控制器路由：`api/auth` `api/documents` `api/tasks` `api/orders` `api/timesheets` `api/dashboard` `api/reports`
- **缺失**：`api/projects`（契约 §6 已定义但无控制器）、`api/resources`（契约 §6 已定义但无控制器）

## 你的范围
1. **项目 CRUD**（契约 §6：`GET/POST /api/projects` `GET/PUT /api/projects/{id}`）
   - 实现 `ProjectsController` + `ProjectService`（或直接走仓储）。
   - 字段按契约 `Project` 实体：Code(唯一)/Name/ClientName/Status/StartDate/EndDate/BoundaryJson。
   - 项目列表需支持按团队/状态筛选（前端项目管理页要用）。
   - `Project.Code` 是飞书订单关联键，写接口需校验唯一。
2. **MinIO 容器接入 + 资料上传端到端验证**
   - `docker-compose.yml` 已定义 MinIO（9000/9001），本机未启动 → 用 `docker compose up -d minio`（如引擎已恢复）启动。
   - `appsettings.json` 的 `MinIO` 段已就位（localhost:9000 / minioadmin）。确认 `MinioStorage` 上传/取 URL/删除可用。
   - 端到端：POST 一个测试文件 → MinIO 有对象 → 数据库有元数据 → readiness 计算正确。
3. **资源仪表盘接口**（契约 §6：`GET /api/resources/metrics`，若时间允许）
   - 7 指标计算（P2 中轨资源仪表盘的前置）：每人负荷/任务数/逾期数/完成率/技能匹配等。
   - 若本期时间紧，可先返回最小可用结构并注释说明，不阻塞前端。
4. **验收现有接口**：用种子账号逐一口径验证，把结果写进交付说明。

## 铁律
- 只改后端 Domain/Application/Infrastructure/Tests 及 Api/Controllers、appsettings.json、docker-compose.yml。
- **Program.cs 禁止直接改**：新服务注册写扩展方法放 `backend/HkSzBim.Api/Extensions/`，交付时告知主协调合并。
- 不改契约字段；如需新增路由/字段，先改 `tasks/00-统一契约.md` 并登记变更。
- 业务规则写单元测试（项目 Code 唯一校验、资源指标计算各至少一例）。
- 交付前全过：`dotnet build backend/HkSzBim.Api` + `dotnet test backend/HkSzBim.Tests`。

## 交付
- 代码 + 交付说明（改动文件清单、接口验证记录 curl 示例、MinIO 联调结果、构建/测试全过截图）。

## 分支协作
- 你在当前 worktree 分支（`master-2`）工作，完成后提交到该分支，**不要合并 master**，告知主协调集成。