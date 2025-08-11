using System.Security.Claims;
using FirstAllyBanking.Core.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.IdentityModel.JsonWebTokens;
using Newtonsoft.Json;

namespace FirstAllyBanking.Core.Helpers
{
    // logs all changes to the db table
    public class AuditInterceptor : SaveChangesInterceptor
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuditInterceptor(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            var context = eventData.Context;
            var entries = context.ChangeTracker.Entries()
                .Where(e => e.State == EntityState.Modified || e.State == EntityState.Added || e.State == EntityState.Deleted)
                .ToList(); 

            var auditLogs = new List<TableAuditLog>();

            foreach (var entry in entries)
            {
                var auditLog = new TableAuditLog
                {
                    TableName = entry.Entity.GetType().Name,
                    Operation = entry.State.ToString(),
                    OldValues = SerializeEntity(entry.OriginalValues),
                    NewValues = SerializeEntity(entry.CurrentValues),
                    ModifiedAt = DateTime.UtcNow,
                    ModifiedBy = GetUserId() // _userContext.CurrentUserId
                };

                auditLogs.Add(auditLog); // Add to the list instead of modifying the context during iteration
            }

            // After the loop, add all the audit logs to the context
            if (auditLogs.Any())
            {
                context.Set<TableAuditLog>().AddRange(auditLogs);
            }

            return base.SavingChangesAsync(eventData, result, cancellationToken);
        }

        // Custom serialization function to avoid circular references
        private string SerializeEntity(PropertyValues propertyValues)
        {
            var settings = new JsonSerializerSettings
            {
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                NullValueHandling = NullValueHandling.Ignore,  // You can add this if you want to exclude nulls
                Formatting = Formatting.Indented  // Makes it more readable in logs (optional)
            };

            return JsonConvert.SerializeObject(propertyValues.ToObject(), settings);
        }

        private string? GetUserId()
        {
            var user = _httpContextAccessor.HttpContext?.User;
            if (user == null)
                return null;

            return user.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? user.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
        }
    }




    //public class AuditInterceptor : SaveChangesInterceptor
    //{
    //    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    //    {
    //        var context = eventData.Context;
    //        var entries = context.ChangeTracker.Entries()
    //            .Where(e => e.State == EntityState.Modified || e.State == EntityState.Added || e.State == EntityState.Deleted);

    //        foreach (var entry in entries)
    //        {
    //            var auditLog = new TableAuditLog
    //            {
    //                TableName = entry.Entity.GetType().Name,
    //                Operation = entry.State.ToString(),
    //                OldValues = JsonConvert.SerializeObject(entry.OriginalValues),
    //                NewValues = JsonConvert.SerializeObject(entry.CurrentValues),
    //                ModifiedAt = DateTime.UtcNow,
    //                ModifiedBy = ""//_userContext.CurrentUserId
    //            };

    //            context.Set<TableAuditLog>().Add(auditLog);
    //        }

    //        //return new ValueTask<InterceptionResult<int>>(result);


    //        return base.SavingChangesAsync(eventData, result, cancellationToken);
    //    }
    //}
}
