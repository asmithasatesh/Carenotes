using System.Text.Json;
using System.Text.Json.Serialization;
using CareNotes.Api.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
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
