using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;
using ReadNewsAPI.DTOs.Requestl;
using ReadNewsAPI.DTOs.Response;
using ReadNewsAPI.Mails;

namespace ReadNewsAPI.Controller;

[Route("api/auth")]
[ApiController]
public class AuthenticationController : ControllerBase
{
    public readonly IUserService _userService;
    private readonly ILogger<AuthenticationController> _logger;
    private readonly IMailServices _mailServices;
    private readonly ITokenService _tokenService;

    public AuthenticationController(IUserService userService, ILogger<AuthenticationController> logger, IMailServices mailServices, ITokenService tokenService)
    {
        _userService = userService;
        _logger = logger;
        _mailServices = mailServices;
        _tokenService = tokenService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto register)
    {
        if (register == null)
        {
            return BadRequest("Invalid registration data.");
        }
        var result = await _userService.RegisterAsync(register);

        if(!result)
            return BadRequest(new ErrorResponse
            {
                Message = "Registration failed. Please try again."
            });
        
        return Ok("Registration successful.");

    }

    [HttpPost("verify-email")]
    public async Task<IActionResult> VerifyEmail([FromBody]VerifyEmailRequest request)
    {

        if (string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.Otp))
        {
            return BadRequest(new ErrorResponse
            {
                Message = "Email and OTP are required."
            });
        }
        await _userService.VerifyEmailAsync(request.Email, request.Otp);
        return Ok("Email verification successful.");
    }
    [HttpGet("resend-otp/{email}")]
    public async Task<IActionResult> ResendOtp(string email)
    {
        if (string.IsNullOrEmpty(email))
        {
            return BadRequest(new ErrorResponse
            {
                Message = "Email is required."
            });
        }

        var result =  await _userService.ResendOtpAsync(email);
        if(result) return Ok("OTP resent successfully.");

        return StatusCode( StatusCodes.Status500InternalServerError,new ErrorResponse
        {
            Message = "Failed to resend OTP. Please try again."
        });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto login)
    {
        if (login == null)
        {
            return BadRequest(new ErrorResponse
            {
                Message = "Invalid login data."
            });
        }

        var tokens = await _userService.LoginAsync(login);

        return Ok(tokens);
    }

    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request)
    {
        var tokens = await _tokenService.RefreshToken(request);

        return Ok(tokens);
    }
}
