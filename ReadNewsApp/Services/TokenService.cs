using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ReadNewsApp.Services;

public class TokenService : ITokenService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ApiService _apiService;
    private readonly IConfiguration _configuration;

    public TokenService(IHttpContextAccessor httpContextAccessor, ApiService apiService, IConfiguration configuration)
    {
        _httpContextAccessor = httpContextAccessor;

        _configuration = configuration;
        _apiService = apiService;
    }

    public async Task<string?> GetAccessTokenAsync()
    {
        // Lấy access token từ HttpContext 
        var token = _httpContextAccessor?.HttpContext?.Session.GetString("AccessToken");
        return token;
    }

    public async Task<string> RefreshTokenAsync()
    {
        // Lấy refresh token từ nơi lưu trữ
        var refreshToken = _httpContextAccessor.HttpContext.Session.GetString("RefreshToken");
        var accessToken = _httpContextAccessor.HttpContext.Session.GetString("AccessToken");
        if (string.IsNullOrEmpty(refreshToken) || string.IsNullOrEmpty(accessToken))
            return null;

        // Gửi request tới endpoint refresh token
        var refreshRequest = new RefreshTokenRequest
        {
            RefreshToken = refreshToken,
            AccessToken = accessToken
        };

        var response = await _apiService.PostAsync<RefreshTokenRequest>(
            $"api/auth/refresh-token", refreshRequest
            );

        if (response.IsSuccessStatusCode)
        {
            var tokenResponse = await response.Content.ReadFromJsonAsync<TokenResponse>();
            // Lưu trữ token mới
            await StoreTokensAsync(tokenResponse.AccessToken, tokenResponse.RefreshToken);
            return tokenResponse.AccessToken;
        }

        return null;
    }

    public async Task StoreTokensAsync(string accessToken, string refreshToken)
    {
        // Lưu token vào session hoặc nơi lưu trữ khác
        _httpContextAccessor?.HttpContext?.Session.SetString("AccessToken", accessToken);
        _httpContextAccessor?.HttpContext?.Session.SetString("RefreshToken", refreshToken);
    }

    public ClaimsPrincipal? GetPrincipalFromAccessToken(string accessToken)
    {
        var tokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = _configuration["Jwt:Issuer"],
            ValidAudience = _configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                 Encoding.UTF8.GetBytes(_configuration["Jwt:Key"])),
            ValidateLifetime = false // Allow expired token
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        try
        {
            var principal = tokenHandler.ValidateToken(accessToken, tokenValidationParameters, out var securityToken);
            if (securityToken is not JwtSecurityToken jwtSecurityToken ||
                !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
            {
                return null;
            }

            return principal;
        }
        catch
        {
            return null;
        }
    }
}
