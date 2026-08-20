using HkSzBim.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HkSzBim.Infrastructure.Data;

public class HkSzBimDbContext : IdentityDbContext<AppUser, IdentityRole<Guid>, Guid>
{
    public HkSzBimDbContext(DbContextOptions<HkSzBimDbContext> options) : base(options) { }

    public DbSet<Team> Teams => Set<Team>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<TaskItem> Tasks => Set<TaskItem>();
    public DbSet<Document> Documents => Set<Document>();
    public DbSet<Timesheet> Timesheets => Set<Timesheet>();
    public DbSet<OrderSync> OrderSyncs => Set<OrderSync>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Project>().HasIndex(p => p.Code).IsUnique();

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
}
