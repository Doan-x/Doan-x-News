using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using NuGet.Common;
using ReadNewsAPI.DTOs.Requestl;
using ReadNewsAPI.Helpers;
using ReadNewsAPI.Models;
using ReadNewsAPI.Repository;
using ReadNewsAPI.Repository.Implemention;
using ReadNewsAPI.Services;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Authentication;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ReadNewsAPI.Services.Implemention;

public class TokenService : ITokenService
{
    private readonly ITokenRepository _tokenRepository;
    private readonly ILogger<TokenService> _logger;
    public readonly IConfiguration _configuration;
    private readonly JwtSetting _jwtSetting;
    private readonly IUserRepository _userRepository;

    public TokenService(ITokenRepository tokenRepository, ILogger<TokenService> logger, IConfiguration configuration, IOptions<JwtSetting> options, IUserRepository userRepository)
    {
        _tokenRepository = tokenRepository;
        _logger = logger;
        _configuration = configuration;
        _jwtSetting = options.Value;
        _userRepository = userRepository;
    }

    public async Task<string> CreateOtpToken(int userId)
    {
        var tokenValue = TokenGenerator.GenerateSecureOtp();

        var token = new Models.Token
        {
            UserId = userId,
            TokenType = TokenType.OTP.ToString(),
            Purpose = TokenPurpose.EmailVerification.ToString(),
            TokenValue = tokenValue,
            ExpiresAt = DateTime.Now.AddMinutes(15), // Set expiration time to 15 minutes
        };

        try
        {
            await _tokenRepository.CreateAsync(token);
            await _tokenRepository.SaveChangesAsync();
            _logger.LogInformation("OTP token created successfully for user {UserId}", userId);
            return tokenValue;
            
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating OTP token for user {UserId}", userId);
            throw; // Re-throw the exception to be handled by the caller
        }
    }

    public string GenerateAccesstoken(User user)
    {
        var sercretKey = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(_jwtSetting.Key));

        var credentials = new SigningCredentials(sercretKey, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new Claim(ClaimTypes.Name, user.FullName ?? "Guest"),
            new Claim(ClaimTypes.Email, user.Email!),
        };

        if (user.Roles != null && user.Roles.Any())
        {
            foreach (var role in user.Roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role.RoleName));
            }
        }

        var token = new JwtSecurityToken(
            issuer: _jwtSetting.Issuer,
            audience: _jwtSetting.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes((int)TokenExpirationMinutes.AccessToken),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public string GenerateRefreshtoken()
    {
        var randomNumber = new byte[32];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomNumber);
        return Convert.ToBase64String(randomNumber);
    }

    public ClaimsPrincipal? GetPrincipalFromAccessToken(string accessToken)
    {
        var tokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = _jwtSetting.Issuer,
            ValidAudience = _jwtSetting.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(
                 Encoding.UTF8.GetBytes(_jwtSetting.Key)),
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

    public async Task<TokenResponse> RefreshToken(RefreshTokenRequest request)
    {
        var principal = GetPrincipalFromAccessToken(request.AccessToken);
        if (principal == null) throw new AuthenticationException("Invalid access token");

        var userIdString = principal.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userIdString == null) throw new AuthenticationException("Invalid token claims");

        try
        {
            int userId = Int32.Parse(userIdString);

            var storedRefreshToken = await _tokenRepository.GetByAsync(t => t.UserId == userId && t.TokenValue == request.RefreshToken);
            if (storedRefreshToken == null) throw new ArgumentException("Invalid refresh token");

            if (storedRefreshToken.ExpiresAt < DateTime.UtcNow) throw new ArgumentException("Refresh token expired");

            if (storedRefreshToken.IsUsed) throw new ArgumentException("Refresh token has been used");

            var user = await _userRepository.GetByAsync(u => u.UserId == userId);
            if (user == null) throw new KeyNotFoundException("User not found");

            storedRefreshToken.IsUsed = true;
            await _tokenRepository.UpdateAsync(storedRefreshToken);

            var newAccessToken = GenerateAccesstoken(user);
            var newRefreshToken = GenerateRefreshtoken();

            var newStoredRefreshToken = new Models.Token
            {
                UserId = user.UserId,
                TokenType = TokenType.Token.ToString(),
                Purpose = TokenPurpose.Refresh.ToString(),
                TokenValue = newRefreshToken,
                ExpiresAt = DateTime.Now.AddMinutes((int)TokenExpirationMinutes.RefeshToken)
            };
            await _tokenRepository.CreateAsync(newStoredRefreshToken);
            await _tokenRepository.SaveChangesAsync();

            return new TokenResponse
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken,
            };
        }
        catch (SecurityTokenException ex)
        {
           
           throw new ArgumentException("Token validation failed");
        }     
       
    }
}
