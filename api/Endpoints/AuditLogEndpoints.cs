using CareNotes.Api.Auth;
using CareNotes.Api.Data;
using CareNotes.Api.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace CareNotes.Api.Endpoints;

public record AuditEntryResponse(
    int Id,
    DateTimeOffset OccurredAt,
    string UserName,
    string Role,
    AuditAction Action,
    string EntityName,
    string? ClientName);

public static class AuditLogEndpoints
{
    private const int MaxEntries = 100;

    public static void MapAuditLogEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/audit-log", GetAuditLog).RequireAuthorization(AuthSetup.CoordinatorOnly);
    }

    private static async Task<Ok<List<AuditEntryResponse>>> GetAuditLog(CareNotesDbContext db)
    {
        var entries = await db.AuditEntries
            .OrderByDescending(e => e.Id)
            .Take(MaxEntries)
            .Select(e => new AuditEntryResponse(
                e.Id,
                e.OccurredAt,
                e.UserName,
                e.Role,
                e.Action,
                e.EntityName,
                db.Clients.Where(c => c.Id == e.ClientId).Select(c => c.Name).FirstOrDefault()))
            .ToListAsync();

        return TypedResults.Ok(entries);
    }
}
