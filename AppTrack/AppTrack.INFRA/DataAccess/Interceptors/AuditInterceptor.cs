using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore;

namespace AppTrack.INFRA.Interceptors;

public class AuditInterceptor : SaveChangesInterceptor
{
    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        var context = eventData.Context;
        if (context == null)
            return await base.SavingChangesAsync(eventData, result, cancellationToken);

        foreach (var entry in context.ChangeTracker.Entries())
        {
            var type = entry.Entity.GetType();

            var createdProp = type.GetProperty("CreatedAt");
            var modifiedProp = type.GetProperty("ModifiedAt");
            var deletedProp = type.GetProperty("DeletedAt");

            if (entry.State == EntityState.Added)
            {
                createdProp?.SetValue(entry.Entity, DateTime.UtcNow);
                modifiedProp?.SetValue(entry.Entity, null);
                deletedProp?.SetValue(entry.Entity, null);
            }

            if (entry.State == EntityState.Modified)
            {
                modifiedProp?.SetValue(entry.Entity, DateTime.UtcNow);
                deletedProp?.SetValue(entry.Entity, null);
            }

            if (entry.State == EntityState.Deleted)
            {
                deletedProp?.SetValue(entry.Entity, DateTime.UtcNow);
                entry.State = EntityState.Modified;
            }

        }

        return await base.SavingChangesAsync(eventData, result, cancellationToken);
    }
}