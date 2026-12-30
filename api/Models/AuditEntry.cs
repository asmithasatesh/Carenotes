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
    public AuditAction Action { get; set; }
    public required string EntityName { get; set; }
    public int EntityId { get; set; }
    public DateTimeOffset OccurredAt { get; set; }
}
