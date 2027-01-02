using CareNotes.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CareNotes.Api.Data;

public class CareNotesDbContext(DbContextOptions<CareNotesDbContext> options) : DbContext(options)
{
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Carer> Carers => Set<Carer>();
    public DbSet<Visit> Visits => Set<Visit>();
    public DbSet<CareNote> CareNotes => Set<CareNote>();
    public DbSet<CareRecord> CareRecords => Set<CareRecord>();
    public DbSet<RiskFlag> RiskFlags => Set<RiskFlag>();
    public DbSet<AuditEntry> AuditEntries => Set<AuditEntry>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // Save enums as readable text ("Fall") instead of numbers (0).
        configurationBuilder.Properties<Enum>().HaveConversion<string>();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Deleting a client or carer must never wipe out their visits and notes.
        modelBuilder.Entity<Client>().HasMany(c => c.Visits).WithOne(v => v.Client).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Carer>().HasMany(c => c.Visits).WithOne(v => v.Carer).OnDelete(DeleteBehavior.Restrict);

        // One login belongs to one carer.
        modelBuilder.Entity<Carer>().HasIndex(c => c.KeycloakUserId).IsUnique();
    }
}
