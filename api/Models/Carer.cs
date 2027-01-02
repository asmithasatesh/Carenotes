namespace CareNotes.Api.Models;

public class Carer
{
    public int Id { get; set; }
    public required string Name { get; set; }

    // The id of this carer's login in Keycloak. Null until they have one.
    public string? KeycloakUserId { get; set; }

    public List<Visit> Visits { get; set; } = [];
}
