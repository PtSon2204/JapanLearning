using System.Security.Claims;

namespace JapanLearning.Application.Interfaces
{
    public interface ITokenService
    {
        /// <summary>Tạo Access Token JWT từ claims của user</summary>
        string GenerateAccessToken(IEnumerable<Claim> claims);

        /// <summary>Tạo Refresh Token ngẫu nhiên (lưu vào DB)</summary>
        string GenerateRefreshToken();

        /// <summary>Validate và đọc claims từ một token (kể cả đã hết hạn)</summary>
        ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);

        /// <summary>Lấy userId từ Access Token</summary>
        Guid? GetUserIdFromToken(string token);
    }
}
