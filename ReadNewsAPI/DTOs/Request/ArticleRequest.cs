using System.ComponentModel.DataAnnotations;

namespace ReadNewsAPI.DTOs.Request;

public class ArticleRequest
{
    [Required (ErrorMessage = "Tittle is required")]
    public string Title { get; set; } = null!;
    public string? Thumbnail { get; set; }
    public string? Summary { get; set; }

    public string? Contents { get; set; }
    [Required(ErrorMessage = "Category is required")]
    public int? CategoryId { get; set; }
    public string? Status { get; set; } = ArticleStatus.Draft.ToString();
    public List<string>? Tags { get; set; } = [];

    public int AuthorId { get; set; }

}
