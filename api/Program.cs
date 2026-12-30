using CareNotes.Api.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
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

app.Run();
