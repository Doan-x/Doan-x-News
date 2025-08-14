
using ReadNewsApp.Services;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace ReadNewsApp.Controllers;

public class AuthController : Controller
{
    private readonly ApiService _apiService;
    private readonly ITokenService _tokenService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(ApiService apiService, ITokenService tokenService, ILogger<AuthController> logger)
    {
        _apiService = apiService;
        _tokenService = tokenService;
        _logger = logger;
    }

    [HttpGet("/login")]
    public IActionResult Login()
    {
        return View();
    }
    [HttpPost("/login")]
    public async Task<IActionResult> Login(LoginDto request)
    {
        if (!ModelState.IsValid)
        {
            return View(request);
        }

        var response = await _apiService.PostAsync("api/auth/login", request);
        if (response.IsSuccessStatusCode)
        {
            // Đọc accessToken và refreshToken từ response
            var tokenResponse = await response.Content.ReadFromJsonAsync<TokenResponse>();
            if (tokenResponse == null || string.IsNullOrEmpty(tokenResponse.AccessToken))
            {
                _logger.LogError("Không nhận được token từ máy chủ.");
                TempData["ErrorMessage"] = "Lỗi máy chủ hoặc không xác định. Vui lòng thử lại sau.";
                return View(request);
            }
            // Lưu token vào session
            await _tokenService.StoreTokensAsync(tokenResponse.AccessToken, tokenResponse.RefreshToken);
            // Lấy ClaimsPrincipal từ accessToken
            var principal = _tokenService.GetPrincipalFromAccessToken(tokenResponse.AccessToken);
            if (principal == null)
            {
                _logger.LogError("Không thể tạo ClaimsPrincipal từ accessToken.");  
                TempData["ErrorMessage"] = "Lỗi máy chủ hoặc không xác định. Vui lòng thử lại sau.";
                return View(request);
            }
            // Đăng nhập phiên
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            var role = principal.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role || c.Type == "role")?.Value;

            if (role == "Admin" || role == "admin")
            {
                return RedirectToAction("List", "Admin");
            }
     

            return RedirectToAction("Index", "Home");
        }
        else
        {
            var content = await response.Content.ReadAsStringAsync();
            string errorMessage = "Đăng nhập thất bại. Vui lòng kiểm tra lại thông tin.";
            try
            {
                var error = System.Text.Json.JsonSerializer.Deserialize<ReadNewsApp.Models.ErrorResponse>(content, new System.Text.Json.JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                if (response.StatusCode == System.Net.HttpStatusCode.Forbidden && error?.Message == "EmailNotConfirm")
                {
                    // Chuyển hướng đến ResendOtp
                    return RedirectToAction("ResendOtp", new { email = request.Email });
                }
                if (!string.IsNullOrEmpty(error?.Message))
                {
                    errorMessage = error.Message;
                }
            }
            catch { }
            TempData["ErrorMessage"] = errorMessage;
            return View(request);
        }
    }
    [HttpGet]
    public async Task<IActionResult> ResendOtp(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            TempData["ErrorMessage"] = "Email không hợp lệ.";
            return RedirectToAction("Login");
        }

        var response = await _apiService.GetAsync($"api/auth/resend-otp/{email}");
        if (response.IsSuccessStatusCode)
        {
            TempData["SuccessMessage"] = "Mã xác thực đã được gửi lại. Vui lòng kiểm tra email của bạn.";
        }
        else
        {
            // Có thể đọc nội dung lỗi chi tiết nếu API trả về
            TempData["ErrorMessage"] = "Không thể gửi lại mã xác thực. Vui lòng thử lại sau.";
        }

        return RedirectToAction("ConfirmEmail", new { email });
    }
    [HttpGet("/confirm-email")]
    public  IActionResult ConfirmEmail(string email)
    {
        return View(new ConfimEmailViewModel
        {
            Email = email
        });
    }
    [HttpPost("/confirm-email")]
    public async Task<IActionResult> ConfirmEmail(ConfimEmailViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _apiService.PostAsync<ConfimEmailViewModel>("api/auth/verify-email", model);

        if (result.IsSuccessStatusCode)
        {
            TempData["SuccessMessage"] = "Xác thực email thành công!";
            return RedirectToAction("Login");
        }

        if ((int)result.StatusCode == StatusCodes.Status400BadRequest ||
            (int)result.StatusCode == StatusCodes.Status404NotFound)
        {
            var content = await result.Content.ReadAsStringAsync();
            var errorMessage = "Xác thực thất bại. Vui lòng kiểm tra lại mã OTP hoặc email.";
            try
            {
                var error = JsonSerializer.Deserialize<ErrorResponse>(content, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                errorMessage = error?.Message;
            }
            catch(Exception)
            {
            }
            TempData["ErrorMessage"] = errorMessage;
            return View("ConfirmEmail", model);
        }
        // Trường hợp khác (lỗi server, lỗi không xác định)
        TempData["ErrorMessage"] = "Lỗi máy chủ hoặc không xác định. Vui lòng thử lại sau.";
         return View("ConfirmEmail", model);
    }

    [HttpGet("/register")]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost("/register")]
    public async Task<IActionResult> Register(RegisterDto register)
    {
        if (!ModelState.IsValid)
        {
            return View(register);
        }

        var response = await _apiService.PostAsync("api/auth/register", register);

        if (response.IsSuccessStatusCode)
        {
            // Đăng ký thành công, chuyển hướng sang trang đăng nhập
            return RedirectToAction("ConfirmEmail", new {email = register.Email});
        }
        else
        {
            string errorMessage = "Đã xảy ra lỗi không xác định.";
            try
            {
                var errorResponse = await response.Content.ReadFromJsonAsync<ReadNewsApp.Models.ErrorResponse>();

                if (errorResponse != null)
                {
                    if (errorResponse.Errors != null && errorResponse.Errors.Count > 0)
                    {
                        errorMessage = string.Join("<br/>", errorResponse.Errors);
                    }
                    else if (!string.IsNullOrEmpty(errorResponse.Message))
                    {
                        errorMessage = errorResponse.Message;
                    }
                }
            }
            catch (Exception)
            {
            }

            TempData["ErrorMessage"] = errorMessage;
            return View(register);
        }
    }
    public IActionResult AccessDenied()
    {
        return View();
    }

    [HttpGet("/logout")]
    public async Task<IActionResult> Logout()
    {
        // Đăng xuất phiên
        await HttpContext.SignOutAsync(Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationDefaults.AuthenticationScheme);
        // Xóa token khỏi session
        HttpContext.Session.Remove("AccessToken");
        HttpContext.Session.Remove("RefreshToken");
        return RedirectToAction("Login");
    }
}

public class ConfimEmailViewModel
{
    [Required]
    [EmailAddress]
    public string? Email { get; set; }

    [Required]
    [StringLength(6, MinimumLength = 6, ErrorMessage = "OTP phải có 6 số.")]
    public string Otp { get; set; } = string.Empty;
}