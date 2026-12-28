using System.Security.Cryptography;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;

namespace Chorganize.Api.Tests;

public static class TestKeycloak
{
    public const string Issuer = "https://keycloak.test";
    public const string ApiAudience = "chorganize-api";

    private static readonly SecurityKey SigningKey = CreateSigningKey();

    public static void UseInApi(IWebHostBuilder builder)
    {
        builder.UseSetting("Keycloak:Authority", Issuer);

        // The API normally downloads the issuer and signing keys from Keycloak.
        var keycloakConfiguration = new OpenIdConnectConfiguration { Issuer = Issuer };
        keycloakConfiguration.SigningKeys.Add(SigningKey);

        builder.ConfigureTestServices(services =>
            services.Configure<JwtBearerOptions>(
                JwtBearerDefaults.AuthenticationScheme,
                options => options.Configuration = keycloakConfiguration));
    }

    public static string CreateAccessToken(string userId)
    {
        return CreateToken(CreateTokenDescriptor(userId));
    }

    public static string CreateToken(SecurityTokenDescriptor tokenDescriptor)
    {
        return new JsonWebTokenHandler().CreateToken(tokenDescriptor);
    }

    public static SecurityTokenDescriptor CreateTokenDescriptor(string userId)
    {
        return new SecurityTokenDescriptor
        {
            Issuer = Issuer,
            Audience = ApiAudience,
            IssuedAt = DateTime.UtcNow.AddHours(-1),
            NotBefore = DateTime.UtcNow.AddHours(-1),
            Expires = DateTime.UtcNow.AddMinutes(5),
            Claims = new Dictionary<string, object> { ["sub"] = userId },
            SigningCredentials = new SigningCredentials(SigningKey, SecurityAlgorithms.RsaSha256)
        };
    }

    public static SecurityKey CreateSigningKey()
    {
        return new RsaSecurityKey(RSA.Create(2048)) { KeyId = "test-key" };
    }
}
