using System.Security.Claims;
using CareNotes.Api.Auth;
using CareNotes.Api.Data;
using CareNotes.Api.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace CareNotes.Api.Endpoints;

// Null means the note didn't mention it.
public record CareRecordResponse(
    int Id,
    int CareNoteId,
    bool? MedicationTaken,
    bool? AteWell,
    string? PersonalCare,
    Mood? Mood,
    List<RiskFlagResponse> RiskFlags);

public record RiskFlagResponse(RiskType Type, RiskLevel Level);

public static class CareRecordEndpoints
{
    public static void MapCareRecordEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/notes/{noteId:int}/care-record", GetCareRecord);
    }

    private static async Task<Results<Ok<CareRecordResponse>, NotFound>> GetCareRecord(
        int noteId, ClaimsPrincipal user, CareNotesDbContext db, AuditLog audit)
    {
        var visibleClients = db.Clients.VisibleTo(user);

        var record = await db.CareRecords
            .Where(r => r.CareNoteId == noteId && visibleClients.Contains(r.CareNote.Visit.Client))
            .Select(r => new { r.CareNote.Visit.ClientId, Response = new CareRecordResponse(
                r.Id,
                r.CareNoteId,
                r.MedicationTaken,
                r.AteWell,
                r.PersonalCare,
                r.Mood,
                r.RiskFlags.Select(f => new RiskFlagResponse(f.Type, f.Level)).ToList()) })
            .SingleOrDefaultAsync();

        if (record is null) return TypedResults.NotFound();

        await audit.AddAsync(user, AuditAction.Viewed, nameof(CareRecord), record.Response.Id, record.ClientId);
        return TypedResults.Ok(record.Response);
    }
}
