# 任务书 · Agent F：前端脚手架（Vue 3 + 登录 + 路由守卫 + Mock）

## 目标
搭建前端工程：登录页 + JWT 存储 + 四角色路由守卫 + 主布局框架 + 空页面骨架。后端未就绪前用 mock 数据先行，后端就绪后切真实接口。

## 必读（先读再动手）
- `tasks/00-统一契约.md`（路由/响应格式/角色常量，前端须按此对齐）
- `AGENTS.md`（铁律）
- 后端 API 由 Agent B 提供（可先用 mock 并行）

## 你的范围
1. **工程初始化**：`frontend/` 用 Vite + Vue3 + TS 创建；装 Element Plus + axios + vue-router + pinia + echarts。基础目录：`src/api` `src/router` `src/stores` `src/views` `src/components` `src/layouts`。
2. **API 层**：`src/api/http.ts` axios 实例——baseURL=`/api`，请求拦截器带 `Authorization: Bearer <token>`，响应拦截器统一处理契约第 7 节错误体（`{error:{code,message}}` → ElMessage 提示 + 401 跳登录）。按契约建 `src/api/auth.ts`（login/register/me）。
3. **登录页**：`src/views/LoginView.vue`——账号/密码 → 调 login → 存 token + 用户信息（pinia userStore）→ 按角色跳首页。
4. **路由守卫**：`src/router/index.ts` + `permission.ts`——未登录访问受保护页 → 跳 /login；按角色控制菜单与路由：CompanyAdmin 全量、HkManager 项目管理/派单/仪表盘、SzMember 任务/工时、ClientViewer 仅甲方门户只读。路由 meta 标 role。
5. **主布局**：`src/layouts/MainLayout.vue`——侧边菜单（按角色渲染）+ 顶栏（当前用户 + 退出）。
6. **Mock 并行**：`src/api/mock.ts`——按契约响应格式写 mock 数据（登录返回含 role 的 token、任务列表、看板概览），`VITE_USE_MOCK=true` 时走 mock，false 时走真实接口（环境变量切换）。
7. **占位页**：projects/tasks/documents/timesheets/orders/dashboard 各建一个占位页（标题 + 说明），供后续 Agent 填充。

## 技术要点
- 用现成的 Element Plus 组件与 vue-element-admin 风格，不自己造 UI 组件。
- Token 存 localStorage，键名统一 `hk_bim_token` / `hk_bim_user`。
- 404 兜底路由 + 500 错误页。
- 构建产物要求：`npm run build` 零错误。

## 边界（明确不做）
- 不做具体业务页面逻辑（看板/资料/派单页面由 Agent G 与后续填充）。
- 不做后端认证实现（那是 Agent B）。
- 不改契约的字段名/角色名（前端与后端必须一致）。

## 验收标准
- [ ] `npm run build` 零错误，`npm run dev` 可启动。
- [ ] mock 模式下登录 → 按角色渲染不同菜单 → 退出清除 token。
- [ ] 未登录访问受保护页跳 /login；无权限路由被拦截提示。
- [ ] 后端就绪后 `VITE_USE_MOCK=false` 可连真实登录接口（提供联调记录）。

## 交付物
- 完整 frontend 工程 + 上述文件
- 交付说明：mock 登录验证、角色菜单差异截图/说明、切换真实接口的验证记录