using Microsoft.EntityFrameworkCore;
using ReadNewsAPI.DbContexts;
using ReadNewsAPI.Migrations;
using ReadNewsAPI.Models;
using System.Threading.Tasks;

namespace ReadNewsAPI.Repository.Implemention;

public class ArticleRepository : GenericInterfaceRepository<Article, int>, IArticleRepository
{

    public ArticleRepository(NewsDbContext context, ILogger<GenericInterfaceRepository<Article, int>> logger)
        : base(context, logger)
    {
    }

    public override async Task<IEnumerable<Article>> GetAllAsync()
    {
        return await Context.Articles
            .Include(a => a.Tags)
            .Include(a => a.Author)
            .Include(a => a.Category)
            .AsSplitQuery()
            .ToListAsync();
    }

    public override async Task<Article?> FindByIdAsync(int id)
    {
        return await Context.Articles
            .Include(a => a.Tags)
            .Include(a => a.Author)
            .Include(a => a.Category)
            .Include(a => a.ArticleContent)
            .AsSplitQuery()
            .FirstOrDefaultAsync(a => a.Id == id);
    }
    public override async Task<Article?> GetByAsync(Func<Article, bool> predicate)
    {
        return await Task.Run(() =>
        {
            return Context.Articles
                   .Include(a => a.Tags)
                   .Include(a => a.Author)
                   .AsSplitQuery()
                   .FirstOrDefault(predicate);
        });
    }

    public IQueryable<Article> GetAllAsQueryable()
    {
        return Context.Articles
             .Include(a => a.Tags)
             .Include(a => a.Author)
             .Include(a => a.Category)
             .AsSplitQuery();
    }
    public override async Task<bool> CreateAsync(Article entity)
    {
        using var transaction = await Context.Database.BeginTransactionAsync();

        try
        {
            var tagNameInputs = entity.Tags.Select(e => e.Name).ToList();
            var existingTags = await Context.Tags
                .Where(t => tagNameInputs.Contains(t.Name))
                .ToListAsync();

            var tagsToAdd = new List<Tag>();

            foreach (var tagName in tagNameInputs.Distinct())
            {
                var existing = existingTags.FirstOrDefault(t => t.Name == tagName);
                if (existing != null)
                {
                    tagsToAdd.Add(existing);
                }
                else
                {
                    var newTag = new Tag { Name = tagName };
                    Context.Tags.Add(newTag);
                    tagsToAdd.Add(newTag);
                }
            }

            entity.Tags = tagsToAdd;

            Context.Articles.Add(entity);
            await Context.SaveChangesAsync();
            await transaction.CommitAsync();

            return true;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            Logger.LogInformation(ex, "Error creating article with tags: {Message}", ex.Message);
            throw new ArgumentException("Creating article error");
        }
    }

    public override async Task<bool> UpdateAsync(Article updatedArticle)
    {
        var transaction = await Context.Database.BeginTransactionAsync();
        try
        {
            var article = await Context.Articles
                .Include(a => a.Tags)
                .FirstOrDefaultAsync(a => a.Id == updatedArticle.Id);

            if (article == null)
                return false;

            article.Title = updatedArticle.Title;
            article.Thumbnail = updatedArticle.Thumbnail;
            article.Summary = updatedArticle.Summary;
            article.Status = updatedArticle.Status;
            article.Contents = updatedArticle.Contents;
            article.CategoryId = updatedArticle.CategoryId;


            var tagNames = updatedArticle.Tags?.Select(t => t.Name.Trim()).Distinct().ToList() ?? new List<string>();

            var existingTags = await Context.Tags
                .Where(t => tagNames.Contains(t.Name))
                .ToListAsync();

            var tagsToUse = new List<Tag>();

            foreach (var tagName in tagNames)
            {
                var existing = existingTags.FirstOrDefault(t => t.Name.Equals(tagName, StringComparison.OrdinalIgnoreCase));
                if (existing != null)
                {
                    tagsToUse.Add(existing);
                }
                else
                {
                    var newTag = new Tag { Name = tagName };
                    Context.Tags.Add(newTag);
                    tagsToUse.Add(newTag);
                }
            }

            article.Tags.Clear();
            await Context.SaveChangesAsync();

            article.Tags = tagsToUse;

 
            Context.Articles.Update(article);
            await Context.SaveChangesAsync();

            await transaction.CommitAsync();
            return true;

        }catch (Exception ex)
        {
            await transaction.RollbackAsync();
            Logger.LogInformation(ex, "Error updating article with tags: {Message}", ex.Message);
            throw new ArgumentException("Updating article error");
        }
    }

    public async Task<bool> DeleteAsync(int articleId)
    {
        await using var transaction = await Context.Database.BeginTransactionAsync();

        try
        {
            var article = await Context.Articles
                .Include(a => a.Tags)
                .Include(a => a.Comments)
                .FirstOrDefaultAsync(a => a.Id == articleId);

            if (article == null)
                return false;

            article.Tags.Clear();
            await Context.SaveChangesAsync();

            if (article.Comments != null && article.Comments.Any())
            {
                Context.Comments.RemoveRange(article.Comments);
                await Context.SaveChangesAsync();
            }

            Context.Articles.Remove(article);
            await Context.SaveChangesAsync();

            await transaction.CommitAsync();
            return true;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            Logger.LogInformation(ex, "Error delete article with tags: {Message}", ex.Message);
            throw new ArgumentException("Delete article error");
        }
    }
}
