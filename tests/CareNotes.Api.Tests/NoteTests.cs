using System.Net;
using System.Net.Http.Json;
using CareNotes.Api.Endpoints;

namespace CareNotes.Api.Tests;

[Collection("Api")]
public class NoteTests(ApiFixture api)
{
    private readonly HttpClient _http = api.ClientFor(TestTokens.MaryId, "Carer");

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Blank_note_is_rejected(string? text)
    {
        var patrick = await GetClient("Patrick Doyle");

        var response = await SaveNote(patrick.TodaysVisit!.Id, text);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Saved_note_becomes_the_clients_last_note()
    {
        var before = await GetClient("Nora Keane");

        var response = await SaveNote(before.TodaysVisit!.Id, "  Ate half her porridge.  ");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var after = await GetClient("Nora Keane");
        Assert.Equal("Ate half her porridge.", after.LastNote!.Text);
        Assert.True(after.TodaysVisit!.HasNote);
    }

    [Fact]
    public async Task Second_note_for_a_visit_is_refused()
    {
        // Tom's visit yesterday already has a note.
        var tom = await GetClient("Tom Brennan");
        var notes = await _http.GetFromJsonAsync<List<NoteResponse>>($"/api/clients/{tom.Id}/notes");
        var existing = Assert.Single(notes!);

        var response = await SaveNote(existing.VisitId, "A different note");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal(existing.Text, (await GetClient("Tom Brennan")).LastNote!.Text);
    }

    [Fact]
    public async Task Note_for_an_unknown_visit_is_not_found()
    {
        var response = await SaveNote(9999, "Hello");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private Task<HttpResponseMessage> SaveNote(int visitId, string? text) =>
        _http.PostAsJsonAsync($"/api/visits/{visitId}/note", new SaveNoteRequest(text));

    private async Task<ClientResponse> GetClient(string name)
    {
        var clients = await _http.GetFromJsonAsync<List<ClientResponse>>("/api/clients", ApiFixture.Json);
        return clients!.Single(c => c.Name == name);
    }
}
