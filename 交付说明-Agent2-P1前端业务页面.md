# 交付说明 · Agent2 P1 前端业务页面（6 页占位 → 真实页面）

> 范围：把前端 6 个占位业务页面（PlaceholderView）填充为真实页面，完成 P1 快轨前端闭环
> 依据：任务书 `tasks/09-P1前端页面-Agent2.md`、`tasks/00-统一契约.md`、`AGENTS.md`、`开发规范.md`
> 分支：`feature/agent2-p1-frontend`（独立 worktree，不合并 master，交由主协调集成）

## 一、改动文件清单（仅限 frontend/src 页面 + api + router 映射行）

### 新增
- `src/views/ProjectsView.vue` — 项目管理：统计卡（总数/进行中/竣工交付）+ 列表 + 新建/编辑对话框 + 详情抽屉，状态用 tag
- `src/views/TasksView.vue` — 任务派单：筛选（项目/执行人/状态）+ 新建（选项目+标题+标准工时+SLA 截止）+ 指派（SzMember 下拉）+ 状态流转（按状态机）+ 表格/任务卡双视图（SLA 倒计时每分钟刷新 + isOverdue 红标）
- `src/views/DocumentsView.vue` — 资料管理：按项目过滤 + 上传（multipart FormData + 进度条 + 类型白名单校验）+ 齐备度进度条（readiness% + gatePassed 徽标）
- `src/views/TimesheetsView.vue` — 工时填报：按日期填报表单 + 工时记录列表（日期范围筛选；SzMember 只显示自己的记录）
- `src/views/OrdersView.vue` — 订单打款：按 projectCode 过滤 + 立即同步按钮 + 支付状态 tag（已收/未收/逾期）
- `src/views/PortalView.vue` — 甲方门户：只读展示项目进度（完成里程碑%）、资料齐备度、里程碑明细、打款状态，无任何写操作
- `src/api/projects.ts` — `getProjects/createProject/updateProject` + 状态归一化 `normalizeProjectStatus`/`projectStatusTagType`
- `src/api/tasks.ts` — `getTasks/createTask/updateTask/assignTask/changeTaskStatus` + 状态机 `TASK_TRANSITIONS`/`canTransition` + `resolveTaskStatus` + `slaInfo` 倒计时
- `src/api/documents.ts` — `getDocuments/getReadiness/uploadDocument`（FormData + onUploadProgress）+ 类型/大小白名单
- `src/api/members.ts` — `getMembers`（指派下拉；后端无 GET /api/users，`MEMBERS_API_PENDING` 强制 mock）
- `src/api/errors.ts` — `hasHttpResponse`/`errorMessage`（统一「真实接口由 http 拦截器弹错、mock 抛 Error 由页面弹」双弹规避）
- `src/api/__tests__/{projects,tasks,documents}.spec.ts` — 新模块单测

### 修改
- `src/api/mock.ts` — 增加 mock 数据与业务规则（项目/任务/文档/成员；任务创建齐备度 95% 门槛、指派 SzMember 校验、状态机流转校验、文档上传进度模拟、readiness 重算）
- `src/api/orders.ts` — `getOrders` 支持 `projectCode` 过滤 + 新增 `syncOrders`
- `src/router/index.ts` — 抽出 `viewMap`，8 个菜单路由全部指向真实组件（仅改页面映射行，meta/roles 未动；未映射菜单仍降级 PlaceholderView）

## 二、页面清单（路由映射）

| 路由 | 页面 | 角色（路由 meta，未改动） |
|---|---|---|
| /dashboard | DashboardView（上轮已交付） | CompanyAdmin/HkManager/SzMember |
| /projects | ProjectsView.vue | CompanyAdmin/HkManager |
| /tasks | TasksView.vue | CompanyAdmin/HkManager/SzMember |
| /documents | DocumentsView.vue | CompanyAdmin/HkManager/SzMember |
| /timesheets | TimesheetsView.vue | CompanyAdmin/SzMember |
| /orders | OrdersView.vue | CompanyAdmin/HkManager |
| /reports | ReportsView.vue（上轮已交付） | CompanyAdmin/HkManager |
| /portal | PortalView.vue | ClientViewer |

## 三、接口对接与联调记录

| 接口 | 状态 | 说明 |
|---|---|---|
| `GET/POST /api/projects`、`PUT /api/projects/{id}` | **mock 先行** | Agent1 本轮补，接口未合入。`PROJECTS_API_PENDING=true` 强制 mock，合入后删常量 + 去 `\|\|` 分支即切真实 |
| `GET/POST /api/tasks`、`PUT /api/tasks/{id}`、`POST /api/tasks/{id}/assign`、`POST /api/tasks/{id}/status` | 已就绪（Agent1）| 状态机与后端 TaskStateMachine 一致；新建 409（齐备度不足）→ http 拦截器弹契约错误体 message（mock 由页面弹「资料齐备度未达95%，禁止派单」） |
| `POST /api/documents/upload`、`GET /api/documents?projectId=`、`GET /api/documents/readiness/{id}` | 已就绪（Agent1）| multipart FormData（不手设 Content-Type），上传超时 300s，进度条走 onUploadProgress |
| `GET/POST /api/timesheets` | 已就绪（上轮 Agent2）| SzMember 只能查自己（真实后端已按身份过滤；mock 场景前端兜底按 userId 过滤） |
| `GET /api/orders?projectCode=`、`POST /api/orders/sync` | 已就绪（上轮 Agent2）| 立即同步返回 inserted/updated/unmatched 并 ElMessage 汇总 |
| `GET /api/users`（指派执行人下拉） | **mock 先行** | 契约 §6 未定义此接口，`MEMBERS_API_PENDING=true` 强制 mock；接口就绪后删常量即切 |

### Mock 验证
- `VITE_USE_MOCK=true` 时全部页面可独立演示：登录账号 `admin`/`hk1`/`sz1`/`client`（密码 `Passw0rd!`）
- mock 内置业务规则可被页面触发验证：齐备度 80% 项目（DEMO-002）新建任务被 95% 门槛拦截、指派给非 SzMember 被拒、非法状态流转（Todo→Done）被拒、逾期任务 SLA 红标

## 四、构建与测试结果（全部通过）

```
npm run type-check  → 通过（vue-tsc --noEmit）
npm run build       → 通过（vue-tsc -b && vite build；echarts 大 chunk 警告为既有现象，非错误）
npm test            → Test Files 5 passed，Tests 51 passed（新增 projects 11 + tasks 22 + documents 18 例，覆盖状态机/SLA/门槛/上传白名单/readiness 重算）
```

## 五、待主协调确认 / 后续

1. Agent1 合入 `/api/projects` 后，删除 `src/api/projects.ts` 中 `PROJECTS_API_PENDING` 与 `\|\|` 分支即切真实接口。
2. 若后续增加 `GET /api/users`，删除 `src/api/members.ts` 中 `MEMBERS_API_PENDING` 即切真实。
3. 未改动契约字段/角色名/vite.config.ts/.env/实体；无契约变更，无需回写统一契约。
4. 交付命令三连已全过，可直接提交集成。