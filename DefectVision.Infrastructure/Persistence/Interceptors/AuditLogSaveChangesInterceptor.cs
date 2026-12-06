using DefectVision.Application.Interfaces;
using DefectVision.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System.Text.Json;

namespace DefectVision.Infrastructure.Persistence.Interceptors;

public class AuditLogSaveChangesInterceptor : SaveChangesInterceptor
{
    private readonly ICurrentUserService _currentUserService;

    public AuditLogSaveChangesInterceptor(ICurrentUserService currentUserService)
    {
        _currentUserService = currentUserService;
    }

    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        await LogAuditAsync(eventData.Context, cancellationToken);
        return await base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private async Task LogAuditAsync(DbContext? context, CancellationToken cancellationToken)
    {
        if (context == null) return;

        context.ChangeTracker.DetectChanges();

        var entries = context.ChangeTracker.Entries()
            .Where(e => e.Entity is not AuditLog &&
                        (e.State == EntityState.Added || e.State == EntityState.Modified || e.State == EntityState.Deleted))
            .ToList();

        if (entries.Count == 0) return;

        var auditEntries = new List<AuditLog>();
        var userId = _currentUserService.UserId;

        foreach (var entry in entries)
        {
            var auditEntry = new AuditLog
            {
                EntityName = entry.Entity.GetType().Name,
                ActionType = entry.State.ToString(),
                UserID = userId,
                CreatedAt = DateTime.UtcNow
            };

            var keyValues = entry.Properties
                .Where(p => p.Metadata.IsPrimaryKey())
                .Select(p => p.CurrentValue?.ToString() ?? "null");
            auditEntry.EntityID = string.Join(",", keyValues);

            var oldValues = new Dictionary<string, object?>();
            var newValues = new Dictionary<string, object?>();

            foreach (var property in entry.Properties)
            {
                if (property.IsTemporary) continue;
                string propertyName = property.Metadata.Name;

                switch (entry.State)
                {
                    case EntityState.Added:
                        newValues[propertyName] = property.CurrentValue;
                        break;
                    case EntityState.Deleted:
                        oldValues[propertyName] = property.OriginalValue;
                        break;
                    case EntityState.Modified:
                        if (property.IsModified)
                        {
                            oldValues[propertyName] = property.OriginalValue;
                            newValues[propertyName] = property.CurrentValue;
                        }
                        break;
                }
            }

            if (oldValues.Count > 0)
                auditEntry.OldValue = JsonSerializer.Serialize(oldValues);
            if (newValues.Count > 0)
                auditEntry.NewValue = JsonSerializer.Serialize(newValues);

            auditEntries.Add(auditEntry);
        }

        await context.Set<AuditLog>().AddRangeAsync(auditEntries, cancellationToken);
    }
}
