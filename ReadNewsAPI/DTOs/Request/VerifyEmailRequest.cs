using System.ComponentModel.DataAnnotations;

namespace ReadNewsAPI.DTOs.Request;

public class VerifyEmailRequest
{
    [Required(ErrorMessage = "OTP is required.")]
    public  string? Otp { get; set; }
    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email format.")]
    public  string? Email { get; set; }
}
