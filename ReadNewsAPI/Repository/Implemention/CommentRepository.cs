
namespace ReadNewsAPI.Repository.Implemention;

public class CommentRepository(NewsDbContext context, ILogger<GenericInterfaceRepository<Comment, int>> logger) 
    :  GenericInterfaceRepository<Comment, int>(context, logger), ICommentRepository
{
}
