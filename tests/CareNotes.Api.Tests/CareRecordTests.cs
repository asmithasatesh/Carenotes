using System.Net;
using System.Net.Http.Json;
using CareNotes.Api.Endpoints;
using CareNotes.Api.Models;

namespace CareNotes.Api.Tests;

[Collection("Api")]
public class CareRecordTests(ApiFixture api)
{
    private readonly HttpClient _http = api.ClientFor(TestTokens.ClaireId, "Coordinator");

    [Fact]
    public async Task Things_the_note_did_not_mention_stay_null()
    {
        var clients = await _http.GetFromJsonAsync<List<ClientResponse>>("/api/clients", ApiFixture.Json);
        var bridie = clients!.Single(c => c.Name == "Bridie Walsh");
        var notes = await _http.GetFromJsonAsync<List<NoteResponse>>($"/api/clients/{bridie.Id}/notes");

        var record = await _http.GetFromJsonAsync<CareRecordResponse>(
            $"/api/notes/{notes!.Single().Id}/care-record", ApiFixture.Json);

        Assert.False(record!.AteWell);
        Assert.Null(record.MedicationTaken);
        Assert.Equal([new RiskFlagResponse(RiskType.NotEating, RiskLevel.High)], record.RiskFlags);
    }

    [Fact]
    public async Task Unknown_note_has_no_care_record()
    {
        var response = await _http.GetAsync("/api/notes/9999/care-record");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
