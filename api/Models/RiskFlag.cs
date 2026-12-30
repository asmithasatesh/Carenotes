namespace CareNotes.Api.Models;

public enum RiskType
{
    Fall,
    MissedMedication,
    NotEating,
    LowMood
}

public enum RiskLevel
{
    Low,
    High
}

public class RiskFlag
{
    public int Id { get; set; }

    public int CareRecordId { get; set; }
    public CareRecord CareRecord { get; set; } = null!;

    public RiskType Type { get; set; }
    public RiskLevel Level { get; set; }
}
