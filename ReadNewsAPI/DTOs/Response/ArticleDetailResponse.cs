using System.ComponentModel;

namespace ReadNewsAPI.DTOs.Response;

public class ArticleDetailResponse: ArticleResponse
{
    //public float? Reating { get; set; }
    public List<ArticleContentResponse> Content { get; set; } = [];
    //public MediaResponse? Media { get; set; }
    //CommentResponse? CommentResponse { get; set; }


 }
public partial class ArticleContentResponse
{
    public int Id { get; set; }

    public string? Type { get; set; } 
    public int Order { get; set; }

    public string? Url { get; set; }

    public string? Text { get; set; }
}


