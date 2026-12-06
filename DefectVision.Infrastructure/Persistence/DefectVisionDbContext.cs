using DefectVision.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DefectVision.Infrastructure.Persistence;

public class DefectVisionDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, int>
{
    public DefectVisionDbContext(DbContextOptions<DefectVisionDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<RolePermission>()
            .HasKey(rp => new { rp.RoleId, rp.PermissionId });

        foreach (var relationship in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
        {
            relationship.DeleteBehavior = DeleteBehavior.Restrict;
        }

        modelBuilder.Entity<ViscoRejectOverall>(entity =>
        {
            entity.ToTable("UGP_IFX_VISCO_Rejects_Overall");
            entity.HasIndex(e => e.ProdDate);
            entity.HasIndex(e => e.MESLotID);
            entity.HasIndex(e => e.USMDevice);
        });

        modelBuilder.Entity<Average>(entity =>
        {
            entity.ToTable("Average");
            entity.HasIndex(e => e.ReportDate);
            entity.HasIndex(e => e.LotId);
            entity.HasIndex(e => e.Device);
        });

        modelBuilder.Entity<DevicePackageSetup>(entity =>
        {
            entity.ToTable("DevicePackageSetup");
            entity.HasIndex(e => e.DeviceCode).IsUnique();
        });

        modelBuilder.Entity<StationSetup>(entity =>
        {
            entity.ToTable("StationSetup");
            entity.HasIndex(e => e.StationName).IsUnique();
        });

        modelBuilder.Entity<RejectCodeSetup>(entity =>
        {
            entity.ToTable("RejectCodeSetup");
            entity.HasIndex(e => new { e.StationSetupId, e.UserRejectCode }).IsUnique();
        });

        modelBuilder.Entity<SeverityThresholdSetup>(entity =>
        {
            entity.ToTable("SeverityThresholdSetup");
            entity.HasIndex(e => new { e.ThresholdGroup, e.LevelName }).IsUnique();
        });
    }

    public DbSet<Permission> Permissions { get; set; }
    public DbSet<RolePermission> RolePermissions { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }
    public DbSet<ViscoRejectOverall> ViscoRejectsOverall { get; set; }
    public DbSet<Average> Averages { get; set; }
    public DbSet<DevicePackageSetup> DevicePackageSetups { get; set; }
    public DbSet<StationSetup> StationSetups { get; set; }
    public DbSet<RejectCodeSetup> RejectCodeSetups { get; set; }
    public DbSet<SeverityThresholdSetup> SeverityThresholdSetups { get; set; }
}
