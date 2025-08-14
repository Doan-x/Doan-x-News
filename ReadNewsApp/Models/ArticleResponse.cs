using System.Text.Json.Serialization;

namespace ReadNewsApp.Models;
public class ArticleResponse
{
    [JsonPropertyName("articleId")]
    public int ArticleId { get; set; }

    [JsonPropertyName("title")]
    public string? Title { get; set; }

    [JsonPropertyName("summary")]
    public string? Summary { get; set; }

    [JsonPropertyName("author")]
    public AuthorResponse? Author { get; set; }

    [JsonPropertyName("category")]
    public Category? Category { get; set; }

    [JsonPropertyName("publishedAt")]
    public DateTime? PublishedAt { get; set; }

    [JsonPropertyName("status")]
    public string? Status { get; set; }

    [JsonPropertyName("viewCount")]
    public long ViewCount { get; set; }

    [JsonPropertyName("isFeatured")]
    public bool? IsFeatured { get; set; }

    [JsonPropertyName("thumbnail")]
    public string? Thumbnail { get; set; }
    public string? Contents { get; set; }

    [JsonPropertyName("tagResponses")]
    public List<Tag> TagResponses { get; set; } = [] ;
    
    public int TotalComments { get; set; } = 0;
    public List<Comment> Comments { get; set; } = [];
}

public  class Category
{
    [JsonPropertyName("id")]
    public long Id { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("parentId")]
    public long ParentId { get; set; }
}

public  class Tag
{
    [JsonPropertyName("tagId")]
    public long TagId { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }
}

