using System.Text.Json.Serialization;

namespace ReadNewsApp.Models;

public class ArticleDetailResponse: ArticleResponse
{
    [JsonPropertyName("content")]
    public List<ArticleContent> ArticleContents { get; set; } = [];
}
public class ArticleContent
{
    [JsonPropertyName("id")]
    public long Id { get; set; }

    [JsonPropertyName("type")]
    public string? Type { get; set; }

    [JsonPropertyName("order")]
    public long Order { get; set; }

    [JsonPropertyName("url")]
    public string? Url { get; set; }

    [JsonPropertyName("text")]
    public string? Text { get; set; }
}
