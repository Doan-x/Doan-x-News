using System.Security.Claims;

namespace ReadNewsApp.Services;

public interface ITokenService
{
    public Task<string> GetAccessTokenAsync();
    public Task<string> RefreshTokenAsync();
    public Task StoreTokensAsync(string accessToken, string refreshToken);
    public ClaimsPrincipal? GetPrincipalFromAccessToken(string accessToken);
}
