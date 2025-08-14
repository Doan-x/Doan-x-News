using System.ComponentModel.DataAnnotations;

namespace ReadNewsAPI.DTOs.Request;

public class CategoryRequest
{
    [Required(ErrorMessage = "Category name is required.")]
    public string? Name { get; set; }

    public int? ParentId { get; set; } = null ;
}
