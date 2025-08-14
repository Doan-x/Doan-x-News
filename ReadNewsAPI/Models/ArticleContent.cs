using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace ReadNewsAPI.Models;

public partial class ArticleContent
{
    public int Id { get; set; }

    public int ArticleId { get; set; }

    public string? Type { get; set; } = ContentType.Paragraph.ToString();
    [DefaultValue(0)]
    public int Order { get; set; }

    public string? Url { get; set; }

    public string? Text { get; set; }

    public DateTime? UploadedAt { get; set; }

    public virtual Article? Article { get; set; }
}
public enum ContentType
{
    Image,
    Video,
    Audio,
    Paragraph,
    Caption,
    Subtitle,
}