namespace CareNotes.Api.Models;

public class Visit
{
    public int Id { get; set; }

    public int ClientId { get; set; }
    public Client Client { get; set; } = null!;

    public int CarerId { get; set; }
    public Carer Carer { get; set; } = null!;

    public DateTimeOffset StartsAt { get; set; }
    public DateTimeOffset EndsAt { get; set; }

    // Null until the carer writes the note.
    public CareNote? CareNote { get; set; }
}
