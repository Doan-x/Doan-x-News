using Newtonsoft.Json.Linq;
using ReadNewsAPI.DTOs.Request;
using ReadNewsAPI.DTOs.Response;
using ReadNewsAPI.Models;
using ReadNewsAPI.Repository;
using ReadNewsAPI.Services;
using System.Threading.Tasks;

namespace ReadNewsAPI.Services.Implemention
{
    public class ArticleService : IArticleService
    {
        private readonly IArticleRepository _articleRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IUserRepository _userRepository;
        private readonly ILogger<ArticleService> _logger;
        private readonly IMapper _mapper;

        public ArticleService(IArticleRepository articleRepository, ILogger<ArticleService> logger, IMapper mapper, ICategoryRepository categoryRepository, IUserRepository userRepository)
        {
            _articleRepository = articleRepository;
            _logger = logger;
            _mapper = mapper;
            _categoryRepository = categoryRepository;
            _userRepository = userRepository;
        }

        public async Task<int> AddAsync(ArticleRequest article, int authorId)
        {

            var articleEntity = _mapper.Map<Article>(article);
            articleEntity.AuthorId = authorId; // Set the author ID from the request

            var result = await _articleRepository.CreateAsync(articleEntity);
            if (result)
            {
                await _articleRepository.SaveChangesAsync();
                return articleEntity.Id;
            }
            else
            {
                throw new Exception("Failed to create article");
            }
        }

        public async Task DeleteAsync(int articleId)
        {
            var article = await _articleRepository.FindByIdAsync(articleId);

            if (article == null)
            {
                throw new KeyNotFoundException($"Article with ID {articleId} not found.");
            }
            if(article.Status == ArticleStatus.Published.ToString())
            {
                throw new ArgumentException($"Aritcle  is published and cannot be deleted.");
            }
            var result = await _articleRepository.DeleteAsync(articleId);
            if (!result)
            {
                throw new Exception($"Failed to delete article .");
            }
            return;
        }

        public async Task<IEnumerable<ArticleResponse>> GetAllAsync()
        {
           var articles = await _articleRepository.GetAllAsync();
            if (articles == null || !articles.Any())
            {
                throw new KeyNotFoundException("No articles found.");
            }
            var articleResponses = _mapper.Map<IEnumerable<ArticleResponse>>(articles);
            return articleResponses;
        }

        public async Task<ArticleDetailResponse?> GetByIdAsync(int id)
        {
            var article = await _articleRepository.FindByIdAsync(id) ?? throw new KeyNotFoundException($"Article with ID {id} not found.");
            var articleResponse = _mapper.Map<ArticleDetailResponse>(article);
            return articleResponse;
        }

        public async Task UpdatePropertyAsync(int id, Action<Article> updateAction)
        {
            var article = await _articleRepository.FindByIdAsync(id);
            if (_articleRepository.FindByIdAsync(id) == null)
            {
                throw new KeyNotFoundException($"Article with ID {id} not found.");
            }
            updateAction(article!);            
            await _articleRepository.SaveChangesAsync();
        }

        public async Task UpdateAsync(ArticleRequest articleRequest, int id)
        {
            var articleExitsted = await _articleRepository.FindByIdAsync(id);
            if (articleExitsted == null)
            {
                throw new KeyNotFoundException($"Article with ID {id} not found.");
            }
            if(articleExitsted.Status == ArticleStatus.Pending.ToString())
            {
                throw new ArgumentException($"Article with ID {id} is pending and cannot be updated.");
            }

            articleExitsted = _mapper.Map<Article>(articleRequest);
            articleExitsted.Id = id; 

           
            await  _articleRepository.UpdateAsync(articleExitsted);

            await _articleRepository.SaveChangesAsync();
        }

        public async Task<IEnumerable<ArticleResponse>> GetByCategoryAsync(int categoryId)
        {
            var category = await _categoryRepository.FindByIdAsync(categoryId) 
                ?? throw new ArgumentNullException($"Category with Id {categoryId} isn't existed");

            var articles = await _articleRepository.GetAllByAsync(a => a.CategoryId, categoryId, a => a.Category, a => a.Author).ToListAsync() 
                ?? throw new Exception($"Not found articles with  category Id {categoryId}");

            var articleResponses = _mapper.Map<IEnumerable<ArticleResponse>>(articles);
            return articleResponses;
        }

        public IQueryable<ArticleResponse> GetAllAsQueryable()
        {
            var articles = _articleRepository.GetAllAsQueryable() ?? throw new KeyNotFoundException("No articles found.");
            var articleResponses = _mapper.ProjectTo<ArticleResponse>(articles, _mapper.ConfigurationProvider);
            return articleResponses;
        }

        public async Task<IQueryable> GetByAuthor(int authorId) { 
            var author = await _userRepository.FindByIdAsync(authorId)
                ?? throw new KeyNotFoundException($"Author with ID {authorId} not found.");

            var articles = _articleRepository.GetAllBy<Article>(a=> a.AuthorId == authorId, true, a=> a.Comments, a => a.Category, a => a.Tags).OrderByDescending(a => a.CreatedAt);
            if (articles == null || !articles.Any())
            {
                throw new KeyNotFoundException($"No articles found for author with ID {authorId}.");
            }
            var articleResponses = _mapper.ProjectTo<ArticleResponse>(articles, _mapper.ConfigurationProvider);            
            return articleResponses;
        }

        public async Task UpdateStatus(int articleId, string status)
        {
            var article = await _articleRepository.FindByIdAsync(articleId);
            if (article == null)
            {
                throw new KeyNotFoundException($"Article with ID {articleId} not found.");
            }
            
            if(status.Equals(ArticleStatus.Published.ToString(), StringComparison.CurrentCultureIgnoreCase))
            {
                article.PublishedAt = DateTime.Now;
            }
            article.Status = status;

            await _articleRepository.SaveChangesAsync();
        }
    }
}
