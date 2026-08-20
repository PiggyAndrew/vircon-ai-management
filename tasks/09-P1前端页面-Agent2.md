# 任务书 · Agent2（下一轮）：P1 收尾·前端业务页面

## 目标
把前端 6 个占位业务页面填充为真实页面，对接已就绪的后端接口（`VITE_USE_MOCK=false`），完成 P1 快轨的前端闭环。

## 必读（先读再动手）
- `tasks/00-统一契约.md`（路由/响应格式/角色，前端须按此对齐）
- `AGENTS.md`（铁律）
- `开发规范.md`（代码/测试/发布标准）
- 上一轮交付：主协调已完成并合并进 master（`772c355`），前端脚手架 + 看板页 + 报表页已实现

## 当前前端现状（已交付）
- 脚手架：Vue3+Vite+TS+Element Plus+Pinia+路由守卫+主布局 ✅
- 真实页面：`DashboardView.vue`（总览看板+SignalR 刷新）、`ReportsView.vue`（ECharts 月报）✅
- 占位页面：`PlaceholderView.vue`（"模块建设中"）
- 菜单路由（`src/router/index.ts`）：`/dashboard` `/projects` `/tasks` `/documents` `/timesheets` `/orders` `/reports` `/portal`
- API 层：`src/api/`（auth/tasks/documents/timesheets/orders/dashboard/reports + mock.ts）
- 环境：`VITE_USE_MOCK=false`（真实接口，连 localhost:5162，vite 已代理 /api + /hubs）

## 你的范围（6 个页面，全部替换占位）
1. **项目管理页** `src/views/ProjectsView.vue`（角色：CompanyAdmin/HkManager）
   - 项目列表（表格：Code/Name/ClientName/Status/起止日期）+ 新建项目对话框 + 详情抽屉。
   - 对接 `GET/POST /api/projects`、`GET/PUT /api/projects/{id}`（Agent1 本轮补，接口未就绪前按契约 mock，就绪后切换）。
   - 状态用 tag 显示（准备/建模/碰撞/竣工/交付）。
2. **任务派单页** `src/views/TasksView.vue`（角色：CompanyAdmin/HkManager/SzMember）
   - 任务列表（筛选：项目/执行人/状态）+ 新建任务（选项目+标题+标准工时+SLA 截止）+ 指派（选执行人）+ 状态流转按钮（按状态机）。
   - 任务卡视图：标题/项目/执行人/齐备度当时值/SLA 倒计时/isOverdue 红标。
   - 对接 `GET/POST /api/tasks`、`GET/PUT /api/tasks/{id}`、`POST /api/tasks/{id}/assign`、`POST /api/tasks/{id}/status`。
   - 新建时若返回 409（齐备度不足）→ ElMessage 显示契约错误体 message。
3. **资料管理页** `src/views/DocumentsView.vue`（角色：CompanyAdmin/HkManager/SzMember）
   - 项目资料列表（按项目过滤）+ 上传按钮（multipart，选文件+项目）+ 齐备度进度条（readiness 百分比 + gatePassed 徽标）。
   - 对接 `POST /api/documents/upload`、`GET /api/documents?projectId=`、`GET /api/documents/readiness/{projectId}`。
   - 上传走 axios FormData，显示上传进度。
4. **工时填报页** `src/views/TimesheetsView.vue`（角色：CompanyAdmin/SzMember）
   - 按日期填工时（选项目/任务/小时/备注）+ 我的工时列表。
   - 对接 `POST /api/timesheets`、`GET /api/timesheets`。
   - SzMember 只能看到并填报自己的工时（后端已按用户过滤）。
5. **订单打款页** `src/views/OrdersView.vue`（角色：CompanyAdmin/HkManager）
   - 订单/每期打款列表（按 projectCode 过滤）+ "立即同步"按钮（调 `/api/orders/sync`）+ 支付状态 tag。
   - 对接 `GET /api/orders?projectCode=`、`POST /api/orders/sync`。
6. **甲方门户页** `src/views/PortalView.vue`（角色：ClientViewer）
   - 只读展示：本甲方项目进度（完成率）+ 里程碑 + 打款状态。仅调用只读接口，无任何写操作。

## 技术要点
- 全部用 Element Plus 现成组件，不自己造 UI。
- 组件风格对齐现有 `DashboardView.vue`（布局/卡片/表格用法）。
- 新页面在 `src/router/index.ts` 菜单映射处替换 `PlaceholderView` → 对应真实组件，路由 meta 不变。
- 表单校验用 Element Plus rules；错误统一走 `src/api/http.ts` 拦截器（ElMessage + 401 跳登录）。
- 时间字段用 Element Plus date-picker，格式化 `YYYY-MM-DD`。

## 铁律
- 只改 `frontend/src/` 下你自己的页面与 `src/api` 对应模块、`src/router/index.ts`（仅页面映射行）。
- 不改契约字段名/角色名；后端接口未就绪时 mock 先行（参照 `mock.ts` 模式），就绪后切真实接口并留联调记录。
- 不改 `vite.config.ts` / `.env`（主协调管）。
- 交付前全过：`npm run type-check` + `npm run build` + `npm test`。

## 交付
- 6 个页面 + 路由映射 + 交付说明（页面清单、mock 验证记录、真实接口联调记录、构建/测试全过截图）。

## 分支协作
- 你在当前 worktree 分支（`master-3`）工作，完成后提交到该分支，**不要合并 master**，告知主协调集成。