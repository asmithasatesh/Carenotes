using System.Security.Claims;
using CareNotes.Api.Data;
using CareNotes.Api.Models;

namespace CareNotes.Api.Auth;

// Writes down who did what. If the entry can't be saved the request fails, so nothing goes unrecorded.
public class AuditLog(CareNotesDbContext db)
{
    public async Task AddAsync(
        ClaimsPrincipal user, AuditAction action, string entityName, int? entityId = null, int? clientId = null)
    {
        db.AuditEntries.Add(new AuditEntry
        {
            UserId = user.KeycloakId(),
            UserName = user.FindFirstValue("name") ?? user.KeycloakId(),
            Role = user.IsInRole(Roles.Coordinator) ? Roles.Coordinator : Roles.Carer,
            Action = action,
            EntityName = entityName,
            EntityId = entityId,
            ClientId = clientId,
            OccurredAt = DateTimeOffset.UtcNow
        });
        await db.SaveChangesAsync();
    }
}
