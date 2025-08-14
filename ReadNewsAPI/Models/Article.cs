using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text.Json.Serialization;

namespace ReadNewsAPI.Models;

public partial class Article
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Summary { get; set; }
    public string? Thumbnail { get; set; }

    public int? AuthorId { get; set; }

    public int? CategoryId { get; set; }    
    public string Status { get; set; } = ArticleStatus.Draft.ToString();
    public string? Contents { get; set; }
    public int? ViewCount { get; set; }
    public DateTime? PublishedAt { get; set; } = DateTime.UtcNow;

    public DateTime? CreatedAt { get; set; } = DateTime.UtcNow;

    public virtual User? Author { get; set; }
    [JsonIgnore]
    public virtual Category? Category { get; set; }

    [JsonIgnore]
    public virtual ICollection<Comment> Comments { get; set; } = [];
    [JsonIgnore]
    public virtual ICollection<ArticleContent> ArticleContent { get; set; } = [];
    [JsonIgnore]
    public virtual ICollection<Tag> Tags { get; set; } = [];
    [JsonIgnore]
    public virtual ICollection<ArticleReaction> ArticleReactions { get; set; } = [];
}
public enum ArticleStatus
{
    Draft = 0,
    Published = 1,
    Pending = 3,
    Rejected = 2
}
