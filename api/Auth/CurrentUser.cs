using System.Security.Claims;
using CareNotes.Api.Models;

namespace CareNotes.Api.Auth;

public static class CurrentUser
{
    // "sub" is the user's fixed id in Keycloak. Usernames can change, this can't.
    public static string KeycloakId(this ClaimsPrincipal user) =>
        user.FindFirstValue("sub") ?? throw new InvalidOperationException("The token has no user id.");

    // Coordinators see every visit, everyone else only their own.
    public static IQueryable<Visit> VisibleTo(this IQueryable<Visit> visits, ClaimsPrincipal user)
    {
        if (user.IsInRole(Roles.Coordinator)) return visits;

        var userId = user.KeycloakId();
        return visits.Where(v => v.Carer.KeycloakUserId == userId);
    }

    // A carer's clients are the people they have a visit with.
    public static IQueryable<Client> VisibleTo(this IQueryable<Client> clients, ClaimsPrincipal user)
    {
        if (user.IsInRole(Roles.Coordinator)) return clients;

        var userId = user.KeycloakId();
        return clients.Where(c => c.Visits.Any(v => v.Carer.KeycloakUserId == userId));
    }
}
