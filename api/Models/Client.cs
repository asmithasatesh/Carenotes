namespace CareNotes.Api.Models;

public class Client
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public DateOnly DateOfBirth { get; set; }
    public required string Area { get; set; }
    public required string CarePlan { get; set; }

    public List<Visit> Visits { get; set; } = [];
}
