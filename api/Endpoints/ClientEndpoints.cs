using System.Security.Claims;
using CareNotes.Api.Auth;
using CareNotes.Api.Data;
using CareNotes.Api.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace CareNotes.Api.Endpoints;

public record ClientResponse(
    int Id,
    string Name,
    int Age,
    string Area,
    string CarePlan,
    LastNoteResponse? LastNote,
    TodaysVisitResponse? TodaysVisit,
    List<RiskType> Risks);

public record LastNoteResponse(string Text, DateTimeOffset CreatedAt);

public record TodaysVisitResponse(int Id, DateTimeOffset StartsAt, DateTimeOffset EndsAt, bool HasNote);

public static class ClientEndpoints
{
    public static void MapClientEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/clients");

        group.MapGet("/", GetClients);
        group.MapGet("/{id:int}", GetClient);
    }

    private static async Task<Ok<List<ClientResponse>>> GetClients(
        ClaimsPrincipal user, CareNotesDbContext db, AuditLog audit)
    {
        var clients = await ToResponse(db.Clients.OrderBy(c => c.Name), user, db).ToListAsync();

        await audit.AddAsync(user, AuditAction.Viewed, "ClientList");
        return TypedResults.Ok(clients);
    }

    private static async Task<Results<Ok<ClientResponse>, NotFound>> GetClient(
        int id, ClaimsPrincipal user, CareNotesDbContext db, AuditLog audit)
    {
        var client = await ToResponse(db.Clients.Where(c => c.Id == id), user, db).SingleOrDefaultAsync();
        if (client is null) return TypedResults.NotFound();

        await audit.AddAsync(user, AuditAction.Viewed, nameof(Client), id, clientId: id);
        return TypedResults.Ok(client);
    }

    private static IQueryable<ClientResponse> ToResponse(
        IQueryable<Client> clients, ClaimsPrincipal user, CareNotesDbContext db)
    {
        var visibleVisits = db.Visits.VisibleTo(user);
        var now = DateTime.Today;
        var today = new DateTimeOffset(now).ToUniversalTime();
        var tomorrow = new DateTimeOffset(now.AddDays(1)).ToUniversalTime();

        return clients.VisibleTo(user).Select(c => new ClientResponse(
            c.Id,
            c.Name,
            // Send the age only: the screens never need the full date of birth.
            now.Year - c.DateOfBirth.Year
                - (c.DateOfBirth.Month > now.Month
                    || (c.DateOfBirth.Month == now.Month && c.DateOfBirth.Day > now.Day) ? 1 : 0),
            c.Area,
            c.CarePlan,
            c.Visits
                .Where(v => v.CareNote != null)
                .OrderByDescending(v => v.CareNote!.CreatedAt)
                .Select(v => new LastNoteResponse(v.CareNote!.Text, v.CareNote.CreatedAt))
                .FirstOrDefault(),
            // With several visits today, show the first one that still needs a note.
            visibleVisits
                .Where(v => v.ClientId == c.Id && v.StartsAt >= today && v.StartsAt < tomorrow)
                .OrderBy(v => v.CareNote != null)
                .ThenBy(v => v.StartsAt)
                .Select(v => new TodaysVisitResponse(v.Id, v.StartsAt, v.EndsAt, v.CareNote != null))
                .FirstOrDefault(),
            // Risks from the latest care record only.
            c.Visits
                .Where(v => v.CareNote!.CareRecord != null)
                .OrderByDescending(v => v.CareNote!.CreatedAt)
                .Take(1)
                .SelectMany(v => v.CareNote!.CareRecord!.RiskFlags)
                .Select(f => f.Type)
                .ToList()));
    }
}
