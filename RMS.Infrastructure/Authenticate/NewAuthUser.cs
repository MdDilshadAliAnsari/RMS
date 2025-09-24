using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using RMS.Infrastructure.Authenticate;

public class NewAuthUser : IAuthenticationUserNew
{
    public JwtSecurityToken CreateTokenNew(List<Claim> authClaims, string issuer, string audience, int jwtExpiretime, string secret)
    {
        var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret)); 
        // Either use parameter jwtExpiretime OR fallback to config
        int tokenValidityInHours = jwtExpiretime > 0
            ? jwtExpiretime
            : int.TryParse(jwtExpiretime.ToString(), out int hrs) ? hrs : 1;

        var token       = new JwtSecurityToken(
            issuer          : issuer,
            audience        : audience,
            expires         : DateTime.UtcNow.AddHours(tokenValidityInHours),
            claims          : authClaims,
            signingCredentials: new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)
        );

        return token;
    }

    public string GenerateRefreshTokenNew()
    {
        var randomNumber = new byte[64];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomNumber);
        return Convert.ToBase64String(randomNumber);
    }

    public ClaimsPrincipal? GetPrincipalFromExpiredTokenNew(string? token, string issuer, string audience, string secret)
    {
        if (string.IsNullOrEmpty(token))
            throw new ArgumentException("Token cannot be null or empty", nameof(token));

        var tokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer              = true,
            ValidIssuer                 = issuer,
            ValidateAudience            = true,
            ValidAudience               = audience,
            ValidateIssuerSigningKey    = true,
            IssuerSigningKey            = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret)),
            ValidateLifetime            = false // Important: allow expired tokens to be validated for refresh
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out SecurityToken securityToken);

        if (securityToken is not JwtSecurityToken jwtSecurityToken ||
            !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
        {
            throw new SecurityTokenException("Invalid token");
        }

        return principal;
    }
}
