using JapanLearning.Application.Interfaces;
using System.Security.Claims;

namespace JapanLearning.Infastructure.Identity
{
    public class JwtTokenService : ITokenService
    {
        public string GenerateAccessToken(IEnumerable<Claim> claims) => throw new NotImplementedException();
        public string GenerateRefreshToken() => throw new NotImplementedException();
        public ClaimsPrincipal? GetPrincipalFromExpiredToken(string token) => throw new NotImplementedException();
        public Guid? GetUserIdFromToken(string token) => throw new NotImplementedException();
    }
}
