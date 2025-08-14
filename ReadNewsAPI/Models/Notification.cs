using System;
using System.Collections.Generic;

namespace ReadNewsAPI.Models;

public partial class Notification
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string? Type { get; set; }

    public string? ReferenceId { get; set; }

    public string? Message { get; set; }

    public bool IsRead { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public virtual User User { get; set; } = null!;
}

public enum NotificationType
{
    NewArticle,
    CommentReply,
    AdminMessage
}