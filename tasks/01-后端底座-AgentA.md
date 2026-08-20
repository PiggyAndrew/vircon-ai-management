# 任务书 · Agent A：后端底座（EF Core 数据骨架）

## 目标
在已建的四层 .NET 解决方案里，完成 Domain 实体 + EF Core DbContext + 迁移 + 种子数据，让全系统有统一的数据库骨架。**你是唯一前置，其他 Agent 都依赖你的产出。**

## 必读（先读再动手）
- `tasks/00-统一契约.md`（实体/角色/路由/响应/命名，以它为准）
- `AGENTS.md`（铁律）
- 后端骨架已存在：`backend/HkSzBim.Domain|Application|Infrastructure|Api`

## 你的范围
1. **Domain**：按契约第 4 节实现全部实体与枚举（Team/AppUser/Project/TaskItem/Document/Timesheet/OrderSync + 各自枚举），放 `backend/HkSzBim.Domain/Entities/`。角色常量放 `Domain/Constants/Roles.cs`。枚举放 `Domain/Enums/`。
2. **Infrastructure**：新增 `HkSzBim.Infrastructure/Data/HkSzBimDbContext.cs`，继承 `IdentityDbContext<AppUser, IdentityRole<Guid>, Guid>`，按契约 DbSet 全部注册（Teams/Projects/Tasks/Documents/Timesheets/OrderSyncs），配置好外键关系（Project→Task、Project→Document、User→Timesheet、Task→AssignedTo）。
3. **迁移**：`dotnet ef migrations add InitialCreate`（需先装 `dotnet-ef` 工具和 `Microsoft.EntityFrameworkCore.Design`）。
4. **种子数据**：Program 启动时 Seed：4 个角色、四角色账号各一个（密码统一 `Passw0rd!`）、示例 HK/SZ 结对团队、示例项目与任务。
5. **依赖注入**：在 `HkSzBim.Api/Program.cs` 注册 DbContext（`AddDbContext<HkSzBimDbContext>`，连接串 `HkSzBim` 从 appsettings 读）——这是你唯一允许改的共享文件。

## 技术要点
- 用现成的 `Microsoft.AspNetCore.Identity.EntityFrameworkCore` + `Npgsql.EntityFrameworkCore.PostgreSQL`（NuGet），不自己写 ORM。
- pgvector 本期不启用，但连接串指向 PostgreSQL。
- 约定大于配置：能省则省，只给必需的 Fluent API 配置。

## 边界（明确不做）
- 不做认证逻辑（那是 Agent B），只建 User 实体与角色表结构。
- 不做任何 Controller / 业务服务。
- 不改契约实体字段，若必须改 → 先改 `00-统一契约.md` 再改代码，并告知主协调者。

## 验收标准
- [ ] `dotnet build` 零错误（整个 backend 解决方案）。
- [ ] 迁移生成成功，`dotnet ef migrations list` 显示 InitialCreate。
- [ ] 种子数据逻辑完整（4 角色 + 4 账号 + 结对团队 + 示例项目/任务）。
- [ ] DbContext 所有 DbSet 与契约一致，无魔法字符串。

## 交付物
- 实体/枚举/常量源码
- `HkSzBimDbContext.cs` + 迁移文件
- 种子数据代码 + Program.cs 注册段
- 交付说明：`dotnet build` 结果截图/文本、迁移状态、种子账号清单