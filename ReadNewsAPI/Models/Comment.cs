using System;
using System.Collections.Generic;

namespace ReadNewsAPI.Models;

public partial class Comment
{
    public int Id { get; set; }

    public int ArticleId { get; set; }

    public int UserId { get; set; }

    public int? ParentCommentId { get; set; }

    public string? Content { get; set; }

    public DateTime? CreatedAt { get; set; } = DateTime.UtcNow;

    public bool IsDeleted { get; set; } = false;

    public virtual Article? Article { get; set; }

    public virtual User? User { get; set; }
}
