namespace CareNotes.Api.Models;

public enum AuditAction
{
    Viewed,
    Created,
    Updated
}

// No foreign keys on purpose: the log must survive whatever happens to the record.
public class AuditEntry
{
    public int Id { get; set; }
    public required string UserId { get; set; }

    // Copied from the login, so old entries still say who it was at the time.
    public required string UserName { get; set; }
    public required string Role { get; set; }

    public AuditAction Action { get; set; }
    public required string EntityName { get; set; }

    // Null when a list was viewed rather than one record.
    public int? EntityId { get; set; }

    // Null for the client list, which isn't about one client.
    public int? ClientId { get; set; }

    public DateTimeOffset OccurredAt { get; set; }
}
