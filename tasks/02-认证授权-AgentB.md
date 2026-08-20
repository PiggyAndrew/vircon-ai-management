# 任务书 · Agent B：认证授权（Identity + JWT + RBAC）

## 目标
实现登录/注册/取当前用户三个接口 + JWT 签发 + 四角色权限控制，让前端能登录并拿到带角色的 Token。

## 必读（先读再动手）
- `tasks/00-统一契约.md`（角色/JWT Claim/路由/响应格式）
- `AGENTS.md`（铁律）
- 依赖 Agent A 的 `AppUser` 实体与 DbContext（A 未就绪时可按契约先写代码，联调前 A 交付）

## 你的范围
1. **Application**：`AuthService` 接口与实现——`LoginAsync(loginDto)` 校验密码 → 生成 JWT（Claims 按契约第 5 节：NameIdentifier=userId、Name=displayName、Role=role、teamId）；`RegisterAsync`（仅 CompanyAdmin 可调，创建用户 + 指定角色）；`GetMeAsync`。
2. **Api**：`AuthController` 三个接口 `POST /api/auth/login`、`POST /api/auth/register`、`GET /api/auth/me`（[Authorize]）。
3. **JWT 配置**：在 `Program.cs` 注册 `AddAuthentication(JwtBearer)` + `AddAuthorization`；JWT 密钥/过期时间从 `appsettings.json` 读（`Jwt:Key/Issuer/Audience/ExpireMinutes`），密钥用占位符并加注释"上线前必须换强密钥"。
4. **RBAC 中间件**：确保 `[Authorize(Roles = Roles.HkManager)]` 等特性生效；未带 Token → 401，无权限 → 403，错误体符合契约第 7 节。

## 技术要点
- 用现成的 `Microsoft.AspNetCore.Authentication.JwtBearer`，不自己写加密。
- 密码存储用 Identity 默认哈希（不自己存明文）。
- `auth/me` 返回：userId/displayName/role/teamId（前端路由守卫要用）。

## 边界（明确不做）
- 不做注册页/前端（那是 Agent F）。
- 不做飞书免登（铁律：只留抽象，本期不做）。
- 不改契约的 Claim 名称与角色常量；改动须先改契约并告知主协调者。

## 验收标准
- [ ] `dotnet build` 零错误。
- [ ] 用种子账号登录返回有效 JWT，解码含 role/teamId。
- [ ] 无 Token 访问 `/api/projects` → 401；ClientViewer 访问写接口 → 403。
- [ ] 注册接口仅 CompanyAdmin 可用。
- [ ] `auth/me` 返回四字段。

## 交付物
- AuthService + AuthController + JWT 配置代码
- appsettings.json 的 Jwt 段
- 交付说明：四个角色的 Token 样例、401/403 验证记录