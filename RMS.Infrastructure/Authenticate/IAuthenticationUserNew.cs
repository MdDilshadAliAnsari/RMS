using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace RMS.Infrastructure.Authenticate
{
    public interface IAuthenticationUserNew
    {
        #region New Auth Class
        JwtSecurityToken CreateTokenNew(List<Claim> authClaims, string issuer, string audience, int jwtExpiretime, string secret);

        string GenerateRefreshTokenNew();

        ClaimsPrincipal? GetPrincipalFromExpiredTokenNew(string? token, string issuer, string audience, string secret);
        #endregion
    }
}
