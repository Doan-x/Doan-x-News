using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ReadNewsApp.Models.Request;

public class CreateArticleRequest
{
    public int? ArticleId { get; set; }
    [Required]
    public string? Title { get; set; }

    public string? Summary { get; set; }

    public string? Status { get; set; }
    [Required]
    public string? Thumbnail { get; set; }
    public List<string> Tags { get; set; } = [];
    [Required]
    public int? CategoryId { get; set; }
    public string? Contents { get;set; }

}

public class CreateArticleViewModel : CreateArticleRequest
{
    public IEnumerable<SelectListItem> CategoryItems { get; set; } = new List<SelectListItem>();
    public IEnumerable<SelectListItem> StatusItems { get; set; } = new List<SelectListItem>();
    public string TagsInput { get; set; } = string.Empty;
    public int AuthorId { get; internal set; }
}
