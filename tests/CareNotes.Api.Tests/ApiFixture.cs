using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;
using CareNotes.Api.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Testcontainers.PostgreSql;

namespace CareNotes.Api.Tests;

// Runs the real API against a temporary Postgres that is thrown away afterwards.
public class ApiFixture : WebApplicationFactory<Program>, IAsyncLifetime
{
    public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:16").Build();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Not "Development", so your own connection string and startup seeding are never used.
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:CareNotes", _postgres.GetConnectionString());

        // Trust the test key instead of asking Keycloak for its keys. Every other check stays real.
        builder.ConfigureTestServices(services =>
            services.Configure<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme, options =>
                options.Configuration = new OpenIdConnectConfiguration
                {
                    Issuer = TestTokens.Issuer,
                    SigningKeys = { TestTokens.Key }
                }));
    }

    public HttpClient ClientFor(string userId, string role)
    {
        var http = CreateClient();
        http.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", TestTokens.Create(userId, role));
        return http;
    }

    public async Task InitializeAsync()
    {
        await _postgres.StartAsync();

        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<CareNotesDbContext>();
        await db.Database.MigrateAsync();
        await SeedData.AddAsync(db);
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        await base.DisposeAsync();
        await _postgres.DisposeAsync();
    }
}

// Every test class in this collection shares one API and one database.
[CollectionDefinition("Api")]
public class ApiCollection : ICollectionFixture<ApiFixture>;
