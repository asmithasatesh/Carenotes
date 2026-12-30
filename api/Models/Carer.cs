namespace CareNotes.Api.Models;

public class Carer
{
    public int Id { get; set; }
    public required string Name { get; set; }

    public List<Visit> Visits { get; set; } = [];
}
