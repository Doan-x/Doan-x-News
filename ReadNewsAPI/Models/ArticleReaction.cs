using System;
using System.Collections.Generic;

namespace ReadNewsAPI.Models;

public partial class ArticleReaction
{
    public int Id { get; set; }

    public int ArticleId { get; set; }

    public int UserId { get; set; }

    public string? Type { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Article? Article { get; set; }

    public virtual User? User { get; set; }
}

public enum ReactionType
{
    Like,
    Dislike,
    Share,
}
