namespace ReadNewsAPI.DTOs.Response;

public class CommentResponse
{
    public int CommentId { get; set; }

    public int? ArticleId { get; set; }

    public Guid? UserId { get; set; }

    public int? ParentCommentId { get; set; }

    public string? Content { get; set; }

    public CommentReactionCounts? ReactionCounts { get; set; }

}
public class CommentReactionCounts
{
    public int Likes { get; set; }
    public int Dislikes { get; set; }
    public int Shares { get; set; }  // Nếu bạn có phản ứng "Share"
}
