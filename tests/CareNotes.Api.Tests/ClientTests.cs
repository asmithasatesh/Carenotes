using System.Net;
using System.Net.Http.Json;
using CareNotes.Api.Endpoints;
using CareNotes.Api.Models;

namespace CareNotes.Api.Tests;

[Collection("Api")]
public class ClientTests(ApiFixture api)
{
    private readonly HttpClient _http = api.ClientFor(TestTokens.ClaireId, "Coordinator");

    [Fact]
    public async Task Clients_come_back_in_name_order()
    {
        var clients = await _http.GetFromJsonAsync<List<ClientResponse>>("/api/clients", ApiFixture.Json);

        Assert.Equal(
            ["Bridie Walsh", "Nora Keane", "Patrick Doyle", "Tom Brennan"],
            clients!.Select(c => c.Name));
    }

    [Fact]
    public async Task Client_shows_risks_from_the_latest_care_record()
    {
        var clients = await _http.GetFromJsonAsync<List<ClientResponse>>("/api/clients", ApiFixture.Json);

        Assert.Equal([RiskType.NotEating], clients!.Single(c => c.Name == "Bridie Walsh").Risks);
    }

    [Fact]
    public async Task Date_of_birth_is_never_sent()
    {
        var json = await _http.GetStringAsync("/api/clients");

        Assert.DoesNotContain("dateOfBirth", json, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Unknown_client_is_not_found()
    {
        var response = await _http.GetAsync("/api/clients/9999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
