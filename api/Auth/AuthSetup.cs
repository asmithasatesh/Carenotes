using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;

namespace CareNotes.Api.Auth;

// These match the role names in keycloak/carenotes-realm.json.
public static class Roles
{
    public const string Carer = "Carer";
    public const string Coordinator = "Coordinator";
}

public static class AuthSetup
{
    public const string CarerOnly = "CarerOnly";
    public const string CoordinatorOnly = "CoordinatorOnly";

    public static void AddCareNotesAuth(this IServiceCollection services, IConfiguration configuration)
    {
        // Checks each token's signature, issuer, audience and expiry, using Keycloak's public keys.
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                configuration.GetSection("Keycloak").Bind(options);

                // Keep Keycloak's own claim names instead of the long Microsoft ones.
                options.MapInboundClaims = false;
                options.TokenValidationParameters.RoleClaimType = "roles";
                options.TokenValidationParameters.NameClaimType = "preferred_username";
            });

        // Every endpoint needs a carer or coordinator unless it says otherwise,
        // so a new endpoint can't be left open by mistake.
        services.AddAuthorizationBuilder()
            .SetFallbackPolicy(new AuthorizationPolicyBuilder()
                .RequireRole(Roles.Carer, Roles.Coordinator)
                .Build())
            .AddPolicy(CarerOnly, policy => policy.RequireRole(Roles.Carer))
            .AddPolicy(CoordinatorOnly, policy => policy.RequireRole(Roles.Coordinator));
    }
}
