namespace ReadNewsAPI.DTOs.Response;

public class CategoryResponse
{
    public int Id { get; set; }
    public string? Name { get; set; }
    
    public int ParentId { get; set; } = 0;
}
