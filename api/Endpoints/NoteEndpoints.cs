using System.Security.Claims;
using CareNotes.Api.Auth;
using CareNotes.Api.Data;
using CareNotes.Api.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace CareNotes.Api.Endpoints;

public record SaveNoteRequest(string? Text);

public record NoteResponse(int Id, int VisitId, string CarerName, string Text, DateTimeOffset CreatedAt);

public static class NoteEndpoints
{
    public static void MapNoteEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/clients/{clientId:int}/notes", GetNotes);
        app.MapPost("/api/visits/{visitId:int}/note", SaveNote).RequireAuthorization(AuthSetup.CarerOnly);
    }

    private static async Task<Results<Ok<List<NoteResponse>>, NotFound>> GetNotes(
        int clientId, ClaimsPrincipal user, CareNotesDbContext db, AuditLog audit)
    {
        if (!await db.Clients.VisibleTo(user).AnyAsync(c => c.Id == clientId)) return TypedResults.NotFound();

        var notes = await db.CareNotes
            .Where(n => n.Visit.ClientId == clientId)
            .OrderByDescending(n => n.CreatedAt)
            .Select(n => new NoteResponse(n.Id, n.VisitId, n.Visit.Carer.Name, n.Text, n.CreatedAt))
            .ToListAsync();

        await audit.AddAsync(user, AuditAction.Viewed, "NoteHistory", clientId: clientId);
        return TypedResults.Ok(notes);
    }

    private static async Task<Results<Created<NoteResponse>, ValidationProblem, NotFound, Conflict<string>>> SaveNote(
        int visitId, SaveNoteRequest request, ClaimsPrincipal user, CareNotesDbContext db, AuditLog audit)
    {
        var text = request.Text?.Trim();
        if (string.IsNullOrEmpty(text))
        {
            return TypedResults.ValidationProblem(new Dictionary<string, string[]>
            {
                ["text"] = ["Write something before saving the note."]
            });
        }

        // The note goes out under the visit's carer, so only that carer may write it.
        var userId = user.KeycloakId();
        var visit = await db.Visits
            .Include(v => v.Carer)
            .SingleOrDefaultAsync(v => v.Id == visitId && v.Carer.KeycloakUserId == userId);
        if (visit is null) return TypedResults.NotFound();

        var note = new CareNote { VisitId = visitId, Text = text, CreatedAt = DateTimeOffset.UtcNow };
        db.CareNotes.Add(note);

        // The note and its audit entry are saved together or not at all.
        await using var transaction = await db.Database.BeginTransactionAsync();
        try
        {
            await db.SaveChangesAsync();
        }
        // The database allows one note per visit, so this also catches a double tap on Save.
        catch (DbUpdateException ex)
            when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            return TypedResults.Conflict("This visit already has a note.");
        }

        await audit.AddAsync(user, AuditAction.Created, nameof(CareNote), note.Id, visit.ClientId);
        await transaction.CommitAsync();

        return TypedResults.Created(
            $"/api/clients/{visit.ClientId}/notes",
            new NoteResponse(note.Id, visitId, visit.Carer.Name, note.Text, note.CreatedAt));
    }
}
