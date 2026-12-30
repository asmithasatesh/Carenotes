namespace CareNotes.Api.Models;

public enum Mood
{
    Low,
    Okay,
    Good
}

// The structured version of a care note. Null means the note didn't mention it.
public class CareRecord
{
    public int Id { get; set; }

    public int CareNoteId { get; set; }
    public CareNote CareNote { get; set; } = null!;

    public bool? MedicationTaken { get; set; }
    public bool? AteWell { get; set; }
    public string? PersonalCare { get; set; }
    public Mood? Mood { get; set; }

    public List<RiskFlag> RiskFlags { get; set; } = [];
}
