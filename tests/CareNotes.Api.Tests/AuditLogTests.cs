using System.Net;
using System.Net.Http.Json;
using CareNotes.Api.Data;
using CareNotes.Api.Endpoints;
using CareNotes.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace CareNotes.Api.Tests;

[Collection("Api")]
public class AuditLogTests(ApiFixture api)
{
    private readonly HttpClient _mary = api.ClientFor(TestTokens.MaryId, "Carer");

    [Fact]
    public async Task Every_view_is_recorded()
    {
        // A new user each run, so entries from other tests don't get mixed in.
        var userId = Guid.NewGuid().ToString();
        var http = api.ClientFor(userId, "Coordinator");

        var bridie = (await GetClients(http)).Single(c => c.Name == "Bridie Walsh");
        await http.GetAsync($"/api/clients/{bridie.Id}");
        var notes = await http.GetFromJsonAsync<List<NoteResponse>>($"/api/clients/{bridie.Id}/notes");
        await http.GetAsync($"/api/notes/{notes!.Single().Id}/care-record");

        var entries = await GetEntries(userId);
        Assert.Equal(["ClientList", "Client", "NoteHistory", "CareRecord"], entries.Select(e => e.EntityName));
        Assert.Equal([null, bridie.Id, bridie.Id, bridie.Id], entries.Select(e => e.ClientId));
        Assert.All(entries, e =>
        {
            Assert.Equal(AuditAction.Viewed, e.Action);
            Assert.Equal("Coordinator", e.Role);
        });
    }

    [Fact]
    public async Task Writing_a_note_is_recorded_once_even_if_it_is_sent_twice()
    {
        var patrick = (await GetClients(_mary)).Single(c => c.Name == "Patrick Doyle");
        var url = $"/api/visits/{patrick.TodaysVisit!.Id}/note";

        var first = await _mary.PostAsJsonAsync(url, new SaveNoteRequest("Ate his lunch."));
        var second = await _mary.PostAsJsonAsync(url, new SaveNoteRequest("Ate his lunch."));

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
        var note = await first.Content.ReadFromJsonAsync<NoteResponse>();
        var created = (await GetEntries(TestTokens.MaryId))
            .Where(e => e.Action == AuditAction.Created && e.ClientId == patrick.Id);
        Assert.Equal(note!.Id, Assert.Single(created).EntityId);
    }

    [Fact]
    public async Task Coordinator_can_read_the_log_newest_first()
    {
        var claire = api.ClientFor(TestTokens.ClaireId, "Coordinator");
        var nora = (await GetClients(claire)).Single(c => c.Name == "Nora Keane");
        await claire.GetAsync($"/api/clients/{nora.Id}");

        var log = await claire.GetFromJsonAsync<List<AuditEntryResponse>>("/api/audit-log", ApiFixture.Json);

        var latest = log![0];
        Assert.Equal(
            ("Test User", "Coordinator", AuditAction.Viewed, "Client", "Nora Keane"),
            (latest.UserName, latest.Role, latest.Action, latest.EntityName, latest.ClientName));
    }

    [Fact]
    public async Task Carer_cannot_read_the_log()
    {
        var response = await _mary.GetAsync("/api/audit-log");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Theory]
    [InlineData("""UPDATE "AuditEntries" SET "UserName" = 'Somebody else'""")]
    [InlineData("""DELETE FROM "AuditEntries" """)]
    [InlineData("""TRUNCATE "AuditEntries" """)]
    public async Task Entries_cannot_be_changed_or_deleted(string sql)
    {
        using var scope = api.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<CareNotesDbContext>();

        var error = await Assert.ThrowsAsync<PostgresException>(() => db.Database.ExecuteSqlRawAsync(sql));

        Assert.Contains("can't be changed or deleted", error.MessageText);
    }

    private async Task<List<AuditEntry>> GetEntries(string userId)
    {
        using var scope = api.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<CareNotesDbContext>();
        return await db.AuditEntries.Where(e => e.UserId == userId).OrderBy(e => e.Id).ToListAsync();
    }

    private static async Task<List<ClientResponse>> GetClients(HttpClient http) =>
        (await http.GetFromJsonAsync<List<ClientResponse>>("/api/clients", ApiFixture.Json))!;
}
