using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace ReadNewsAPI.Models;

public partial class Token
{
    public int TokenId { get; set; }

    public int UserId { get; set; }

    public required string TokenValue { get; set; } = null!;

    public required string TokenType { get; set; }

    public required string Purpose { get; set; }

    public DateTime? CreatedAt { get; set; } = DateTime.Now;
    public DateTime? UpdatedAt { get; set; } = DateTime.Now;

    public DateTime ExpiresAt { get; set; }

    [DefaultValue(false)]
    public bool IsUsed { get; set; } = false;

    public virtual User? User { get; set; }
}

public enum TokenType
{
    OTP = 1,
    JWT = 2,
    Token = 3,
}

public enum TokenPurpose
{
    EmailVerification = 1,
    PasswordReset = 2,
    Refresh = 3,
    Access = 4,
}