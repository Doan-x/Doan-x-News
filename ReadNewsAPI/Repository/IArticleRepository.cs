using ReadNewsAPI.Models;

namespace ReadNewsAPI.Repository;

public interface IArticleRepository: IGenericRepository<Article, int>
{
    public IQueryable<Article> GetAllAsQueryable();
    Task<bool> DeleteAsync(int articleId);
}
