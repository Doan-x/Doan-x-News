namespace ReadNewsAPI.DTOs.Response;

public class AuthorResponse
{
    public int Id { get; set; } // Unique identifier for the author
    public string FullName { get; set; } = string.Empty; // Full name of the author
    public string Email { get; set; } = string.Empty; // Email address of the author
}
