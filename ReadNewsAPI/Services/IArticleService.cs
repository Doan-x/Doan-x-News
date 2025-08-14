using ReadNewsAPI.DTOs.Request;
using ReadNewsAPI.DTOs.Response;
using ReadNewsAPI.Models;

namespace ReadNewsAPI.Services;

public interface IArticleService
{
    Task<int> AddAsync(ArticleRequest article, int authorId);
    Task DeleteAsync(int articleId);
    Task UpdateAsync(ArticleRequest article, int id);
    Task<IEnumerable<ArticleResponse>> GetAllAsync();
    Task<ArticleDetailResponse?> GetByIdAsync(int id);

    Task UpdatePropertyAsync(int id, Action<Article> updateAction);
    Task<IEnumerable<ArticleResponse>> GetByCategoryAsync(int categoryId);

    IQueryable<ArticleResponse> GetAllAsQueryable();
    Task<IQueryable> GetByAuthor(int authorId);

    Task UpdateStatus(int articleId, string status);
}

