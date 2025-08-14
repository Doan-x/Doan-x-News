using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;
using NuGet.Protocol;
using ReadNewsAPI.Exceptions;
using ReadNewsAPI.Mails;
using System.Security.Authentication;
namespace ReadNewsAPI.Services.Implemention;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly ITokenRepository _tokenRepository;

    private readonly ITokenService _tokenService;

    private readonly ILogger<UserService> _logger;
    private readonly IMapper _mapper;
    private readonly IPasswordHasher<User> _passwordHasher;

    private readonly JwtSetting _jwtSetting;

    private readonly NewsDbContext _context;

    private readonly IMailServices _mailServices;

    private readonly IConfiguration _configuration;
    public UserService(IUserRepository userRepository, ILogger<UserService> logger,
        IMapper mapper, IPasswordHasher<User> passwordHasher,
        ITokenService tokenService,
        ITokenRepository tokenRepository,
        IOptions<JwtSetting> jwtSetting, NewsDbContext context,
        IMailServices mailServices, 
        IConfiguration configuration)
    {
        _userRepository = userRepository;
        _logger = logger;
        _mapper = mapper;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
        _tokenRepository = tokenRepository;
        _jwtSetting = jwtSetting.Value;
        _context = context;
        _mailServices = mailServices;
        _configuration = configuration;

    }

    public async Task<bool> RegisterAsync(RegisterDto register)
    {
        var userExists = await _userRepository.GetByAsync(u => u.Email == register.Email);
        if (userExists != null)
        {
            _logger.LogWarning("User with email {Email} already exists.", register.Email);
            throw new ArgumentException("Email already in use");
        }
        var user = _mapper.Map<User>(register);
        user.PasswordHash = _passwordHasher.HashPassword(user, register.Password);

        var roles = await  _context.Roles
                        .Where(r => r.RoleName == UserRoles.User.ToString()).ToListAsync();


        user.Roles = roles;

        var result = await _userRepository.CreateAsync(user);
        if (result)
        {
            _logger.LogInformation("User {Email} registered successfully.", register.Email);

            await _userRepository.SaveChangesAsync();

            var otpToken = await _tokenService.CreateOtpToken(user.UserId);

            var sendMailResponse = await _mailServices.SendMailAsync(new MailContent
            {
                ReceiverEmail = register.Email,
                Subject = "Welcome to ReadNewsAPI",
                Body = $"Hello {register.FullName},<br/>Thank you for registering with ReadNewsAPI. Please verify your email using the OTP: {otpToken}."
            });

            if (string.IsNullOrEmpty(sendMailResponse))
            {
                _logger.LogError("Failed to send verification email to {Email}.", register.Email);

                throw new EmailSendFailedException("Failed to send verification email.");
            }
            return true;
        }
        else
        {
            _logger.LogError("Failed to register user {Email}.", register.Email);
            throw new AuthenticationException("Failed to register user");
        }
    }

    public async Task VerifyEmailAsync(string email, string otp)
    {
        var user = await _userRepository.GetByAsync(u => u.Email == email);
        if (user == null)
        {
            _logger.LogWarning("User not found for email {email}.", email);
            throw new KeyNotFoundException("User not found");
        }

        if (user.IsEmailVerified ?? false)
        {
            _logger.LogWarning("Email already verified for user {email}.", email);
            throw new ArgumentException("Email already verified");
        }

        var token = await _tokenRepository.IsValidOtp(user.UserId, otp);
        if (token == null)
        {
            _logger.LogWarning("Invalid OTP for user {email}.", email);
            throw new ArgumentException("Invalid OTP, check or refesh otp");
        }

        if(DateTime.Now > token.ExpiresAt) throw new ArgumentException("OTP expired, please request a new one.");

        user.IsEmailVerified = true;

        token.IsUsed = true;
        token.UpdatedAt = DateTime.Now;

       await _tokenRepository.UpdateAsync(token);
        await _userRepository.UpdateAsync(user);
        await _userRepository.SaveChangesAsync();
        return;

    }

    public async Task<TokenResponse> LoginAsync(LoginDto login)
    {
        var user = await _context.Users.Where(u => u.Email == login.Email).Include(u => u.Roles).FirstOrDefaultAsync();

        if (user == null)
        {
            _logger.LogWarning("User with email {Email} not found.", login.Email);
            throw new ArgumentException("Email ");
        }
        if (!user.IsEmailVerified ?? false)
        {
            _logger.LogWarning("Email not verified for user {Email}.", login.Email);
            throw new EmailNotVerifiedException("Email not verified, please verify your email first");
        }

        var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, login.Password);
        if (result == PasswordVerificationResult.Failed)
        {
            _logger.LogWarning("Invalid password for user {Email}.", login.Email);
            throw new ArgumentException("Invalid email or password");
        }


        var accessToken = TokenGenerator.GenerateJwtToken(user, _jwtSetting, (int)TokenExpirationMinutes.AccessToken);
        var refeshtoken = _tokenService.GenerateRefreshtoken();

        var tokenEntity = new Token
        {
            UserId = user.UserId,
            TokenType = TokenType.Token.ToString(),
            Purpose = TokenPurpose.Refresh.ToString(),
            TokenValue = refeshtoken,
            ExpiresAt = DateTime.Now.AddMinutes((int)TokenExpirationMinutes.RefeshToken)
        };
        await _tokenRepository.CreateAsync(tokenEntity);
        await _tokenRepository.SaveChangesAsync();

        return new TokenResponse { 
            AccessToken = accessToken,
            RefreshToken = refeshtoken        
        };
    }


    public async Task<bool> ResendOtpAsync(string email)
    {
        var user = await _userRepository.GetByAsync(u => u.Email == email);

        if (user == null)
        {
            _logger.LogWarning("User with email {Email} not found.", email);
            throw new KeyNotFoundException("User not found");
        }
        if (user.IsEmailVerified ?? false)
        {
            _logger.LogWarning("Email already verified for user {Email}.", email);
            throw new ArgumentException("Email already verified");
        }
        // Check if the user has an existing OTP that is still valid
        var existingToken = await _tokenRepository.GetByAsync(t => t.UserId == user.UserId && t.TokenType == TokenType.OTP.ToString() && t.ExpiresAt > DateTime.Now && !t.IsUsed );
        if (existingToken != null)
        {
            _logger.LogInformation(email + " already has a valid OTP, no need to resend.");
            throw new ArgumentException("You already have a valid OTP, no need to resend.");
        }

        var otp = await _tokenService.CreateOtpToken(user.UserId);
        _logger.LogInformation("OTP resent successfully to user {Email}.", email);
        var sendMailResponse = await _mailServices.SendMailAsync(new MailContent
        {
            ReceiverEmail = user.Email,
            Subject = "Welcome to ReadNewsAPI",
            Body = $"Hello {user.FullName},<br/>Thank you for registering with ReadNewsAPI. Please verify your email using the OTP: {otp}."
        });
        return true;
    }

    public Task VerifyEmailAsync(int userId, string otp)
    {
        throw new NotImplementedException();
    }
}
