using ReadNewsAPI.DTOs.Request;
using ReadNewsAPI.DTOs.Response;

namespace ReadNewsAPI.Services;

public interface IUserService
{
    Task<TokenResponse> LoginAsync(LoginDto login);
    Task<bool> RegisterAsync(RegisterDto register);
    Task<bool> ResendOtpAsync(string email);
    Task VerifyEmailAsync(string email, string otp);
}
