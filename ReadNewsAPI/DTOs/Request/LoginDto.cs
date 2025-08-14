using Microsoft.DotNet.Scaffolding.Shared.Messaging;
using System.ComponentModel.DataAnnotations;

namespace ReadNewsAPI.DTOs.Request;

public class LoginDto
{
    [Required(ErrorMessage = "Email is required"), EmailAddress(ErrorMessage = "Email is valid")]
    public string Email { get; set; } = null!;
    [Required(ErrorMessage = "Password is required"),
        MinLength(5, ErrorMessage = "Password must be at least 6 characters long"),
        MaxLength(100, ErrorMessage = "Password must not exceed 100 characters")
        ]
    public required string Password { get; set; } = null!;
}
