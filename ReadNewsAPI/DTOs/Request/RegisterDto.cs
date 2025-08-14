using System.ComponentModel.DataAnnotations;

namespace ReadNewsAPI.DTOs.Request;

public class RegisterDto
{
    [Required(ErrorMessage ="Fullname is required")]
    public string? FullName { get; set; }
    [Required(ErrorMessage = "Email is required"), EmailAddress(ErrorMessage = "Email is invalid")]
    public string Email { get; set; } = string.Empty;
    [Required(ErrorMessage = "Password is required")]
    public string Password { get; set; } = string.Empty;
}
