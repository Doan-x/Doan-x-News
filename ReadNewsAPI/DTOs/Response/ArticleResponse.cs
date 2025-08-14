namespace ReadNewsAPI.DTOs.Response;

public class ArticleResponse
{
    public required int ArticleId { get; set; }
    public required string Title { get; set; }
    public string? Summary { get; set; }
    public string? Contents { get; set; }
    public AuthorResponse? Author { get; set; }
    public CategoryResponse? Category { get; set; }
    public DateTime? PublishedAt { get; set; }
    public string? Status { get; set; }
    public int? ViewCount { get; set; }
    public bool? IsFeatured { get; set; }
    public string? Thumbnail { get; set; }
    public int TotalComments { get; set; } = 0;
    public List<TagResponse>? TagResponses { get; set; }
}
