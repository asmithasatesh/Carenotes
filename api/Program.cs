using System.Text.Json.Serialization;
using CareNotes.Api.Data;
using CareNotes.Api.Endpoints;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddDbContext<CareNotesDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("CareNotes")));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    using var scope = app.Services.CreateScope();
    await SeedData.AddAsync(scope.ServiceProvider.GetRequiredService<CareNotesDbContext>());
}

app.UseHttpsRedirection();

app.MapClientEndpoints();
app.MapNoteEndpoints();
app.MapCareRecordEndpoints();

app.Run();
