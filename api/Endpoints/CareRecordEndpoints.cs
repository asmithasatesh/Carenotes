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
        int noteId, CareNotesDbContext db)
    {
        var record = await db.CareRecords
            .Where(r => r.CareNoteId == noteId)
            .Select(r => new CareRecordResponse(
                r.Id,
                r.CareNoteId,
                r.MedicationTaken,
                r.AteWell,
                r.PersonalCare,
                r.Mood,
                r.RiskFlags.Select(f => new RiskFlagResponse(f.Type, f.Level)).ToList()))
            .SingleOrDefaultAsync();

        return record is null ? TypedResults.NotFound() : TypedResults.Ok(record);
    }
}
