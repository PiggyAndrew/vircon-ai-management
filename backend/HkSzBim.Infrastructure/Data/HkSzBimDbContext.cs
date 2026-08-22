using System.Text.Json;
using HkSzBim.Domain.Entities;
using Version = HkSzBim.Domain.Entities.Version;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace HkSzBim.Infrastructure.Data;

public class HkSzBimDbContext : IdentityDbContext<AppUser, IdentityRole<Guid>, Guid>
{
    public HkSzBimDbContext(DbContextOptions<HkSzBimDbContext> options) : base(options) { }

    // ---- 旧管道（保留，避免破坏既有接口）----
    public DbSet<Team> Teams => Set<Team>();
    public DbSet<Document> Documents => Set<Document>();
    public DbSet<Timesheet> Timesheets => Set<Timesheet>();
    public DbSet<OrderSync> OrderSyncs => Set<OrderSync>();
    public DbSet<TaskItem> Tasks => Set<TaskItem>();

    // ---- WorkPackage 体系（对齐 OpenProject，技术路线V2 §4.1/§4.2）----
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<ProjectStatusDef> ProjectStatusDefs => Set<ProjectStatusDef>();
    public DbSet<ProjectLifecyclePhase> ProjectLifecyclePhases => Set<ProjectLifecyclePhase>();
    public DbSet<ProjectMember> ProjectMembers => Set<ProjectMember>();
    public DbSet<Role> ProjectRoles => Set<Role>();
    public DbSet<GlobalRole> GlobalRoles => Set<GlobalRole>();
    public DbSet<UserGlobalRole> UserGlobalRoles => Set<UserGlobalRole>();
    public DbSet<WorkPackage> WorkPackages => Set<WorkPackage>();
    public DbSet<WorkPackageType> WorkPackageTypes => Set<WorkPackageType>();
    public DbSet<Status> Statuses => Set<Status>();
    public DbSet<Priority> Priorities => Set<Priority>();
    public DbSet<Version> Versions => Set<Version>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<WorkflowTransition> WorkflowTransitions => Set<WorkflowTransition>();
    public DbSet<CustomField> CustomFields => Set<CustomField>();
    public DbSet<CustomValue> CustomValues => Set<CustomValue>();
    public DbSet<Favorite> Favorites => Set<Favorite>();
    public DbSet<WorkPackageRelation> WorkPackageRelations => Set<WorkPackageRelation>();
    public DbSet<Journal> Journals => Set<Journal>();
    public DbSet<Watcher> Watchers => Set<Watcher>();
    public DbSet<TimeEntry> TimeEntries => Set<TimeEntry>();
    public DbSet<WikiPage> WikiPages => Set<WikiPage>();
    public DbSet<AiAgentRun> AiAgentRuns => Set<AiAgentRun>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // ---- 项目 ----
        builder.Entity<Project>(e =>
        {
            e.HasIndex(p => p.Identifier).IsUnique();
            e.HasIndex(p => p.ParentId);
            e.HasOne<Project>().WithMany().HasForeignKey(p => p.ParentId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<ProjectStatusDef>().WithMany().HasForeignKey(p => p.StatusId).OnDelete(DeleteBehavior.SetNull);
            e.HasOne<ProjectLifecyclePhase>().WithMany().HasForeignKey(p => p.LifecyclePhaseId).OnDelete(DeleteBehavior.SetNull);
            JsonList(e.Property(p => p.EnabledModules));
        });

        builder.Entity<ProjectStatusDef>();
        builder.Entity<ProjectLifecyclePhase>();

        // ---- 项目成员 + 角色（JSON 列表列）----
        builder.Entity<ProjectMember>(e =>
        {
            e.HasIndex(m => new { m.ProjectId, m.UserId }).IsUnique();
            e.HasOne<Project>().WithMany().HasForeignKey(m => m.ProjectId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<AppUser>().WithMany().HasForeignKey(m => m.UserId).OnDelete(DeleteBehavior.Restrict);
            JsonList(e.Property(m => m.RoleIds));
        });

        builder.Entity<Role>(e => JsonList(e.Property(r => r.PermissionKeys)));
        builder.Entity<GlobalRole>(e => JsonList(e.Property(r => r.PermissionKeys)));

        // ---- 收藏（对齐 OpenProject Favorite）----
        builder.Entity<Favorite>(e =>
        {
            e.HasIndex(f => new { f.UserId, f.ProjectId }).IsUnique();
            e.HasOne<Project>().WithMany().HasForeignKey(f => f.ProjectId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<UserGlobalRole>(e =>
        {
            e.HasIndex(g => g.UserId).IsUnique();
            e.HasOne<AppUser>().WithMany().HasForeignKey(g => g.UserId).OnDelete(DeleteBehavior.Cascade);
            JsonList(e.Property(g => g.GlobalRoleIds));
        });

        // ---- 工作包 ----
        builder.Entity<WorkPackage>(e =>
        {
            e.HasIndex(w => w.ProjectId);
            e.HasIndex(w => w.ParentId);
            e.HasIndex(w => w.StatusId);
            e.HasIndex(w => w.AssigneeId);
            e.HasIndex(w => w.TypeId);
            e.HasIndex(w => w.VersionId);
            e.HasOne<Project>().WithMany().HasForeignKey(w => w.ProjectId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<WorkPackage>().WithMany().HasForeignKey(w => w.ParentId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<AppUser>().WithMany().HasForeignKey(w => w.AssigneeId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<AppUser>().WithMany().HasForeignKey(w => w.AuthorId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<WorkPackageType>().WithMany().HasForeignKey(w => w.TypeId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<Status>().WithMany().HasForeignKey(w => w.StatusId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<Priority>().WithMany().HasForeignKey(w => w.PriorityId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<Version>().WithMany().HasForeignKey(w => w.VersionId).OnDelete(DeleteBehavior.SetNull);
            e.HasOne<Category>().WithMany().HasForeignKey(w => w.CategoryId).OnDelete(DeleteBehavior.SetNull);
        });

        // ---- 工作包支撑实体 ----
        builder.Entity<WorkPackageType>().HasIndex(t => t.Name).IsUnique();
        builder.Entity<Status>().HasIndex(s => s.Name).IsUnique();
        builder.Entity<Priority>().HasIndex(p => p.Name).IsUnique();
        builder.Entity<Version>(e =>
        {
            e.HasIndex(v => new { v.ProjectId, v.Name }).IsUnique();
            e.HasOne<Project>().WithMany().HasForeignKey(v => v.ProjectId).OnDelete(DeleteBehavior.Cascade);
        });
        builder.Entity<Category>(e =>
        {
            e.HasIndex(c => new { c.ProjectId, c.Name }).IsUnique();
            e.HasOne<Project>().WithMany().HasForeignKey(c => c.ProjectId).OnDelete(DeleteBehavior.Cascade);
        });
        builder.Entity<WorkflowTransition>(e =>
        {
            e.HasIndex(t => new { t.FromStatusId, t.ToStatusId });
            e.HasOne<Status>().WithMany().HasForeignKey(t => t.FromStatusId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<Status>().WithMany().HasForeignKey(t => t.ToStatusId).OnDelete(DeleteBehavior.Restrict);
        });
        builder.Entity<CustomField>().HasIndex(f => f.Name).IsUnique();
        builder.Entity<CustomValue>(e =>
        {
            e.HasIndex(v => new { v.WorkPackageId, v.CustomFieldId }).IsUnique();
            e.HasOne<CustomField>().WithMany().HasForeignKey(v => v.CustomFieldId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<WorkPackage>().WithMany().HasForeignKey(v => v.WorkPackageId).OnDelete(DeleteBehavior.Cascade);
        });
        builder.Entity<WorkPackageRelation>(e =>
        {
            e.HasIndex(r => new { r.FromId, r.ToId, r.RelationType }).IsUnique();
            e.HasOne<WorkPackage>().WithMany().HasForeignKey(r => r.FromId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<WorkPackage>().WithMany().HasForeignKey(r => r.ToId).OnDelete(DeleteBehavior.Restrict);
        });
        builder.Entity<Journal>(e =>
        {
            e.HasIndex(j => j.WorkPackageId);
            e.HasOne<WorkPackage>().WithMany().HasForeignKey(j => j.WorkPackageId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<AppUser>().WithMany().HasForeignKey(j => j.UserId).OnDelete(DeleteBehavior.SetNull);
        });
        builder.Entity<Watcher>(e =>
        {
            e.HasKey(w => new { w.WorkPackageId, w.UserId });
            e.HasOne<WorkPackage>().WithMany().HasForeignKey(w => w.WorkPackageId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<AppUser>().WithMany().HasForeignKey(w => w.UserId).OnDelete(DeleteBehavior.Cascade);
        });
        builder.Entity<TimeEntry>(e =>
        {
            e.HasIndex(t => t.WorkPackageId);
            e.HasIndex(t => t.UserId);
            e.HasIndex(t => t.ProjectId);
            e.HasOne<WorkPackage>().WithMany().HasForeignKey(t => t.WorkPackageId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<AppUser>().WithMany().HasForeignKey(t => t.UserId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<Project>().WithMany().HasForeignKey(t => t.ProjectId).OnDelete(DeleteBehavior.Restrict);
        });
        builder.Entity<WikiPage>(e =>
        {
            e.HasIndex(w => new { w.ProjectId, w.Title }).IsUnique();
            e.HasOne<Project>().WithMany().HasForeignKey(w => w.ProjectId).OnDelete(DeleteBehavior.Cascade);
        });
        builder.Entity<AiAgentRun>(e => e.HasIndex(r => r.CreatedAt));

        // ---- 旧管道（保留）----
        builder.Entity<TaskItem>(e =>
        {
            e.HasIndex(t => t.ProjectId);
            e.HasIndex(t => t.AssignedToId);
            e.HasOne<Project>().WithMany().HasForeignKey(t => t.ProjectId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<AppUser>().WithMany().HasForeignKey(t => t.AssignedToId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Document>(e =>
        {
            e.HasIndex(d => d.ProjectId);
            e.HasOne<Project>().WithMany().HasForeignKey(d => d.ProjectId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Timesheet>(e =>
        {
            e.HasIndex(t => t.UserId);
            e.HasIndex(t => t.ProjectId);
            e.HasOne<AppUser>().WithMany().HasForeignKey(t => t.UserId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<Project>().WithMany().HasForeignKey(t => t.ProjectId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<OrderSync>(e =>
        {
            e.HasIndex(o => new { o.OrderCode, o.PhaseName }).IsUnique();
            e.HasIndex(o => o.ProjectCode);
        });
    }

    /// <summary>List&lt;T&gt; → JSON 文本列（对齐 OpenProject 的序列化数组语义）。</summary>
    private static void JsonList<T>(PropertyBuilder<List<T>> property)
    {
        var converter = new ValueConverter<List<T>, string>(
            v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
            v => string.IsNullOrWhiteSpace(v) ? new List<T>() : JsonSerializer.Deserialize<List<T>>(v, (JsonSerializerOptions?)null) ?? new List<T>());
        var comparer = new ValueComparer<List<T>>(
            (a, b) => a!.SequenceEqual(b!),
            c => c.Aggregate(0, (acc, item) => HashCode.Combine(acc, (object?)item == null ? 0 : item.GetHashCode())),
            c => c.ToList());
        property.HasConversion(converter).Metadata.SetValueComparer(comparer);
    }
}