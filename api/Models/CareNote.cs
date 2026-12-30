namespace CareNotes.Api.Models;

public class CareNote
{
    public int Id { get; set; }

    public int VisitId { get; set; }
    public Visit Visit { get; set; } = null!;

    public required string Text { get; set; }
    public DateTimeOffset CreatedAt { get; set; }

    // Null until the note has been turned into a structured record.
    public CareRecord? CareRecord { get; set; }
}
