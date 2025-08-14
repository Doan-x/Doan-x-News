using ReadNewsAPI.DTOs.Requestl;
using System.Security.Claims;

namespace ReadNewsAPI.Services;

public interface ITokenService
{
    Task<string> CreateOtpToken(int userId);

    ClaimsPrincipal? GetPrincipalFromAccessToken(string accessToken);
    string GenerateAccesstoken(User user);
    string GenerateRefreshtoken();
    Task<TokenResponse> RefreshToken(RefreshTokenRequest request);
}
