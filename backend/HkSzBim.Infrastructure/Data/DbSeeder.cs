using HkSzBim.Domain.Constants;
using HkSzBim.Domain.Entities;
using HkSzBim.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace HkSzBim.Infrastructure.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var db = scope.ServiceProvider.GetRequiredService<HkSzBimDbContext>();

        foreach (var role in Roles.All)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole<Guid>(role));
        }

        await EnsureUserAsync(userManager, "admin", "管理员", Roles.CompanyAdmin, null);
        await EnsureUserAsync(userManager, "hk1", "香港经理", Roles.HkManager, 1);
        await EnsureUserAsync(userManager, "sz1", "深圳建模", Roles.SzMember, 2);
        await EnsureUserAsync(userManager, "client", "甲方只读", Roles.ClientViewer, null);

        if (!db.Teams.Any())
        {
            db.Teams.AddRange(
                new Team { Id = 1, Name = "HK-01", Kind = TeamKind.Hk, PairTeamId = 2 },
                new Team { Id = 2, Name = "SZ-01", Kind = TeamKind.Sz, PairTeamId = 1 });
        }

        if (!db.ProjectStatusDefs.Any())
        {
            db.ProjectStatusDefs.AddRange(
                new ProjectStatusDef { Id = 1, Name = "准备", Color = "#909399" },
                new ProjectStatusDef { Id = 2, Name = "进行中", Color = "#409eff" },
                new ProjectStatusDef { Id = 3, Name = "已暂停", Color = "#e6a23c" },
                new ProjectStatusDef { Id = 4, Name = "已完成", Color = "#67c23a" },
                new ProjectStatusDef { Id = 5, Name = "已关闭", Color = "#909399" });
        }

        if (!db.Projects.Any())
        {
            db.Projects.Add(new Project
            {
                Identifier = "DEMO-001",
                Name = "示例项目",
                ClientName = "示例甲方",
                StatusId = 1
            });
        }

        // ---------- WorkPackage 配置（对齐前端 mock data.ts / admin.ts） ----------
        if (!db.WorkPackageTypes.Any())
        {
            db.WorkPackageTypes.AddRange(
                new WorkPackageType { Id = 1, Name = "任务", Kind = WorkPackageTypeKinds.Task, IsMilestone = false, IsDefault = true },
                new WorkPackageType { Id = 2, Name = "阶段", Kind = WorkPackageTypeKinds.Phase, IsMilestone = false, IsDefault = false },
                new WorkPackageType { Id = 3, Name = "里程碑", Kind = WorkPackageTypeKinds.Milestone, IsMilestone = true, IsDefault = false },
                new WorkPackageType { Id = 4, Name = "缺陷", Kind = WorkPackageTypeKinds.Bug, IsMilestone = false, IsDefault = false },
                new WorkPackageType { Id = 5, Name = "功能", Kind = WorkPackageTypeKinds.Feature, IsMilestone = false, IsDefault = false },
                new WorkPackageType { Id = 6, Name = "用户故事", Kind = WorkPackageTypeKinds.Story, IsMilestone = false, IsDefault = false });
        }

        if (!db.Statuses.Any())
        {
            db.Statuses.AddRange(
                new Status { Id = 1, Name = "新建", IsClosed = false, IsDefault = true, Color = "#909399" },
                new Status { Id = 2, Name = "进行中", IsClosed = false, IsDefault = false, Color = "#409eff" },
                new Status { Id = 3, Name = "待验收", IsClosed = false, IsDefault = false, Color = "#e6a23c" },
                new Status { Id = 4, Name = "已完成", IsClosed = true, IsDefault = false, Color = "#67c23a" },
                new Status { Id = 5, Name = "已关闭", IsClosed = true, IsDefault = false, Color = "#909399" });
        }

        if (!db.Priorities.Any())
        {
            db.Priorities.AddRange(
                new Priority { Id = 1, Name = "低", Position = 1 },
                new Priority { Id = 2, Name = "普通", Position = 2 },
                new Priority { Id = 3, Name = "高", Position = 3 },
                new Priority { Id = 4, Name = "紧急", Position = 4 });
        }

        if (!db.WorkflowTransitions.Any())
        {
            var transitions = new (int From, int To)[]
            {
                (1, 2), (2, 3), (3, 4), (2, 1), (3, 2), (1, 5), (2, 5), (3, 5)
            };
            db.WorkflowTransitions.AddRange(transitions.Select((t, i) => new WorkflowTransition
            {
                Id = i + 1,
                FromStatusId = t.From,
                ToStatusId = t.To
            }));
        }

        // 内置项目角色（对齐前端 admin.ts）
        if (!db.ProjectRoles.Any())
        {
            db.ProjectRoles.AddRange(
                new Role
                {
                    Id = 1,
                    Name = "项目管理员",
                    Description = "项目内全权管理",
                    IsBuiltin = true,
                    BuiltinKind = "admin",
                    PermissionKeys = ProjectPermissions.All.ToList()
                },
                new Role
                {
                    Id = 2,
                    Name = "项目成员",
                    Description = "执行与协作",
                    IsBuiltin = true,
                    BuiltinKind = "member",
                    PermissionKeys = new List<string>
                    {
                        ProjectPermissions.ViewProject, ProjectPermissions.ViewMembers,
                        ProjectPermissions.ViewWorkPackages, ProjectPermissions.AddWorkPackages,
                        ProjectPermissions.EditWorkPackages, ProjectPermissions.ChangeWorkPackageStatus,
                        ProjectPermissions.AddWorkPackageComments, ProjectPermissions.EditOwnWorkPackageComments,
                        ProjectPermissions.AddWorkPackageAttachments, ProjectPermissions.AddWorkPackageWatchers,
                        ProjectPermissions.DeleteWorkPackageWatchers,
                        ProjectPermissions.LogTime, ProjectPermissions.ViewTimeEntries,
                        ProjectPermissions.ViewWikiPages, ProjectPermissions.EditWikiPages,
                        ProjectPermissions.ViewDocuments
                    }
                },
                new Role
                {
                    Id = 3,
                    Name = "只读",
                    Description = "仅查看",
                    IsBuiltin = true,
                    BuiltinKind = "reader",
                    PermissionKeys = new List<string>
                    {
                        ProjectPermissions.ViewProject, ProjectPermissions.ViewMembers,
                        ProjectPermissions.ViewWorkPackages, ProjectPermissions.ViewTimeEntries,
                        ProjectPermissions.ViewWikiPages, ProjectPermissions.ViewDocuments
                    }
                });
        }

        // 内置全局角色 + 用户绑定（对齐前端 admin.ts：admin 是公司管理员）
        if (!db.GlobalRoles.Any())
        {
            db.GlobalRoles.Add(new GlobalRole
            {
                Id = 1,
                Name = "公司管理员",
                Description = "系统级管理员，持有全局管理权限",
                IsBuiltin = true,
                BuiltinKind = "company_admin",
                PermissionKeys = GlobalPermissions.All.ToList()
            });
        }

        if (!db.UserGlobalRoles.Any())
        {
            var adminUser = await userManager.FindByNameAsync("admin");
            if (adminUser is not null)
            {
                db.UserGlobalRoles.Add(new UserGlobalRole
                {
                    UserId = adminUser.Id,
                    GlobalRoleIds = new List<int> { 1 }
                });
            }
        }

        await db.SaveChangesAsync();
    }

    private static async Task EnsureUserAsync(
        UserManager<AppUser> userManager, string username, string displayName, string role, int? teamId)
    {
        if (await userManager.FindByNameAsync(username) is not null) return;

        var user = new AppUser
        {
            UserName = username,
            DisplayName = displayName,
            Email = username,
            TeamId = teamId
        };
        var result = await userManager.CreateAsync(user, "Passw0rd!");
        if (result.Succeeded)
            await userManager.AddToRoleAsync(user, role);
    }
}
