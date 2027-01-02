using System.Security.Cryptography;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace CareNotes.Api.Tests;

// Stands in for Keycloak: signs tokens shaped like the real ones with a key made for this test run.
public static class TestTokens
{
    public const string Issuer = "https://keycloak.test/realms/carenotes";
    public const string Audience = "carenotes-api";

    public const string MaryId = "11111111-1111-4111-8111-111111111111";
    public const string ClaireId = "22222222-2222-4222-8222-222222222222";
    public const string SeanId = "33333333-3333-4333-8333-333333333333";

    public static readonly SecurityKey Key = NewKey();

    public static SecurityKey NewKey() => new SymmetricSecurityKey(RandomNumberGenerator.GetBytes(32));

    public static string Create(
        string userId, string role,
        string audience = Audience, string issuer = Issuer, SecurityKey? key = null, int expiresInMinutes = 5) =>
        new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = issuer,
            Audience = audience,
            NotBefore = DateTime.UtcNow.AddHours(-1),
            Expires = DateTime.UtcNow.AddMinutes(expiresInMinutes),
            Claims = new Dictionary<string, object> 
            {
                ["sub"] = userId,
                ["name"] = "Test User",
                ["roles"] = new[] { role }
            },
            SigningCredentials = new SigningCredentials(key ?? Key, SecurityAlgorithms.HmacSha256)
        });
}
