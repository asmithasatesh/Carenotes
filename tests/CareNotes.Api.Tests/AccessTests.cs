using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using CareNotes.Api.Data;
using CareNotes.Api.Endpoints;
using CareNotes.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CareNotes.Api.Tests;

[Collection("Api")]
public class AccessTests(ApiFixture api)
{
    private readonly HttpClient _mary = api.ClientFor(TestTokens.MaryId, "Carer");
    private readonly HttpClient _claire = api.ClientFor(TestTokens.ClaireId, "Coordinator");

    [Theory]
    [InlineData("GET", "/api/clients")]
    [InlineData("GET", "/api/clients/1")]
    [InlineData("GET", "/api/clients/1/notes")]
    [InlineData("GET", "/api/notes/1/care-record")]
    [InlineData("POST", "/api/visits/1/note")]
    public async Task No_token_is_turned_away(string method, string url)
    {
        var request = new HttpRequestMessage(new HttpMethod(method), url);
        if (method == "POST") request.Content = JsonContent.Create(new SaveNoteRequest("Hello"));

        var response = await api.CreateClient().SendAsync(request);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Bad_tokens_are_turned_away()
    {
        var tokens = new Dictionary<string, string>
        {
            ["wrong key"] = TestTokens.Create(TestTokens.MaryId, "Carer", key: TestTokens.NewKey()),
            ["wrong audience"] = TestTokens.Create(TestTokens.MaryId, "Carer", audience: "account"),
            ["wrong issuer"] = TestTokens.Create(TestTokens.MaryId, "Carer", issuer: "https://example.com"),
            ["expired"] = TestTokens.Create(TestTokens.MaryId, "Carer", expiresInMinutes: -30)
        };

        foreach (var (problem, token) in tokens)
        {
            Assert.True(await GetStatus(token) == HttpStatusCode.Unauthorized, problem);
        }
    }

    [Fact]
    public async Task Changing_the_role_inside_a_token_breaks_it()
    {
        var carer = TestTokens.Create(TestTokens.MaryId, "Carer").Split('.');
        var coordinator = TestTokens.Create(TestTokens.MaryId, "Coordinator").Split('.');

        // A coordinator's contents with the signature from Mary's own token.
        var edited = $"{carer[0]}.{coordinator[1]}.{carer[2]}";

        Assert.Equal(HttpStatusCode.Unauthorized, await GetStatus(edited));
    }

    [Fact]
    public async Task Family_cannot_see_the_staff_endpoints()
    {
        var response = await api.ClientFor(TestTokens.SeanId, "Family").GetAsync("/api/clients");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Carer_sees_only_their_own_clients()
    {
        var clients = await GetClients(_mary);

        Assert.Equal(["Nora Keane", "Patrick Doyle", "Tom Brennan"], clients.Select(c => c.Name));
    }

    [Fact]
    public async Task Carer_with_no_visits_sees_nobody()
    {
        Assert.Empty(await GetClients(api.ClientFor("someone-new", "Carer")));
    }

    [Fact]
    public async Task Another_carers_client_looks_like_it_does_not_exist()
    {
        var bridie = (await GetClients(_claire)).Single(c => c.Name == "Bridie Walsh");
        var note = (await _claire.GetFromJsonAsync<List<NoteResponse>>($"/api/clients/{bridie.Id}/notes"))!.Single();

        var responses = new[]
        {
            await _mary.GetAsync($"/api/clients/{bridie.Id}"),
            await _mary.GetAsync($"/api/clients/{bridie.Id}/notes"),
            await _mary.GetAsync($"/api/notes/{note.Id}/care-record"),
            await _mary.PostAsJsonAsync($"/api/visits/{note.VisitId}/note", new SaveNoteRequest("Hello"))
        };

        Assert.All(responses, r => Assert.Equal(HttpStatusCode.NotFound, r.StatusCode));
    }

    [Fact]
    public async Task Coordinator_cannot_write_a_note()
    {
        var patrick = (await GetClients(_claire)).Single(c => c.Name == "Patrick Doyle");

        var response = await _claire.PostAsJsonAsync(
            $"/api/visits/{patrick.TodaysVisit!.Id}/note", new SaveNoteRequest("Hello"));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Carer_is_not_offered_another_carers_visit_to_a_shared_client()
    {
        // Tom is Mary's client too, but today's visit is Liam's.
        using (var scope = api.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<CareNotesDbContext>();
            db.Visits.Add(new Visit
            {
                Client = await db.Clients.SingleAsync(c => c.Name == "Tom Brennan"),
                Carer = await db.Carers.SingleAsync(c => c.Name == "Liam Sample"),
                StartsAt = new DateTimeOffset(DateTime.Today.AddHours(15)).ToUniversalTime(),
                EndsAt = new DateTimeOffset(DateTime.Today.AddHours(16)).ToUniversalTime()
            });
            await db.SaveChangesAsync();
        }

        var seenByClaire = (await GetClients(_claire)).Single(c => c.Name == "Tom Brennan");
        var seenByMary = (await GetClients(_mary)).Single(c => c.Name == "Tom Brennan");
        var response = await _mary.PostAsJsonAsync(
            $"/api/visits/{seenByClaire.TodaysVisit!.Id}/note", new SaveNoteRequest("Hello"));

        Assert.Null(seenByMary.TodaysVisit);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private async Task<HttpStatusCode> GetStatus(string token)
    {
        var http = api.CreateClient();
        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return (await http.GetAsync("/api/clients")).StatusCode;
    }

    private static async Task<List<ClientResponse>> GetClients(HttpClient http) =>
        (await http.GetFromJsonAsync<List<ClientResponse>>("/api/clients", ApiFixture.Json))!;
}
