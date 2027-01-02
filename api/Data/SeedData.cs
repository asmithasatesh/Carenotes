using CareNotes.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CareNotes.Api.Data;

// Invented people for development only. Never put real client data here.
public static class SeedData
{
    // Mary's fixed id in keycloak/carenotes-realm.json.
    private const string MaryKeycloakId = "11111111-1111-4111-8111-111111111111";

    public static async Task AddAsync(CareNotesDbContext db)
    {
        if (await db.Clients.AnyAsync())
        {
            await LinkMaryAsync(db);
            await AddTodaysVisitsAsync(db);
            return;
        }

        var mary = new Carer { Name = "Mary Joyce", KeycloakUserId = MaryKeycloakId };
        var liam = new Carer { Name = "Liam Sample" };

        var nora = new Client
        {
            Name = "Nora Keane",
            DateOfBirth = new DateOnly(1942, 3, 14),
            Area = "North",
            CarePlan = "Help with washing, breakfast and morning tablets"
        };
        var patrick = new Client
        {
            Name = "Patrick Doyle",
            DateOfBirth = new DateOnly(1947, 6, 2),
            Area = "East",
            CarePlan = "Prepare lunch, prompt medication and go for a short walk"
        };
        var bridie = new Client
        {
            Name = "Bridie Walsh",
            DateOfBirth = new DateOnly(1938, 9, 21),
            Area = "South",
            CarePlan = "Prepare dinner and check fluids"
        };
        var tom = new Client
        {
            Name = "Tom Brennan",
            DateOfBirth = new DateOnly(1953, 5, 8),
            Area = "West",
            CarePlan = "Company and help with shopping"
        };

        db.Visits.AddRange(
            // Yesterday: every visit has a note and a care record.
            NewVisit(nora, mary, At(-1, 9, 0), At(-1, 9, 45),
                "Ate a full breakfast and was in good spirits.",
                new CareRecord { AteWell = true, Mood = Mood.Good }),
            NewVisit(tom, mary, At(-1, 17, 0), At(-1, 17, 40),
                "Quiet today and did not want to go out.",
                new CareRecord
                {
                    Mood = Mood.Low,
                    RiskFlags = [new RiskFlag { Type = RiskType.LowMood, Level = RiskLevel.Low }]
                }),
            NewVisit(patrick, mary, At(-1, 17, 45), At(-1, 18, 15),
                "Walked to the gate and back. Took his tablets.",
                new CareRecord { MedicationTaken = true }),
            NewVisit(bridie, liam, At(-1, 17, 45), At(-1, 18, 25),
                "Left most of her dinner. Drank some tea.",
                new CareRecord
                {
                    AteWell = false,
                    RiskFlags = [new RiskFlag { Type = RiskType.NotEating, Level = RiskLevel.High }]
                }),

            // Today: no notes yet.
            NewVisit(nora, mary, At(0, 9, 0), At(0, 9, 45)),
            NewVisit(patrick, mary, At(0, 11, 0), At(0, 11, 45)));

        await db.SaveChangesAsync();
    }

    // Databases seeded before logins existed have a Mary without one.
    private static async Task LinkMaryAsync(CareNotesDbContext db)
    {
        var mary = await db.Carers.FirstOrDefaultAsync(c => c.Name == "Mary Joyce");
        if (mary is null || mary.KeycloakUserId is not null) return;

        mary.KeycloakUserId = MaryKeycloakId;
        await db.SaveChangesAsync();
    }

    // Gives Nora and Patrick a visit each new day, so there is always a note to write.
    private static async Task AddTodaysVisitsAsync(CareNotesDbContext db)
    {
        if (await db.Visits.AnyAsync(v => v.StartsAt >= At(0, 0, 0))) return;

        var mary = await db.Carers.FirstOrDefaultAsync(c => c.Name == "Mary Joyce");
        var nora = await db.Clients.FirstOrDefaultAsync(c => c.Name == "Nora Keane");
        var patrick = await db.Clients.FirstOrDefaultAsync(c => c.Name == "Patrick Doyle");
        if (mary is null || nora is null || patrick is null) return;

        db.Visits.AddRange(
            NewVisit(nora, mary, At(0, 9, 0), At(0, 9, 45)),
            NewVisit(patrick, mary, At(0, 11, 0), At(0, 11, 45)));
        await db.SaveChangesAsync();
    }

    private static Visit NewVisit(
        Client client, Carer carer, DateTimeOffset startsAt, DateTimeOffset endsAt,
        string? note = null, CareRecord? record = null) => new()
    {
        Client = client,
        Carer = carer,
        StartsAt = startsAt,
        EndsAt = endsAt,
        CareNote = note is null
            ? null
            : new CareNote { Text = note, CreatedAt = endsAt.AddMinutes(5), CareRecord = record }
    };

    // Local time on a day relative to today, converted because Postgres only accepts UTC here.
    private static DateTimeOffset At(int daysFromToday, int hour, int minute) =>
        new DateTimeOffset(DateTime.Today.AddDays(daysFromToday).AddHours(hour).AddMinutes(minute))
            .ToUniversalTime();
}
