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
