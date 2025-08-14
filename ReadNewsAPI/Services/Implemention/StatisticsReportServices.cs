namespace ReadNewsAPI.Services.Implemention;

public class StatisticsReportServices: IStatisticsReportServices
{
    private readonly IArticleRepository _articleRepository;
    private readonly IUserRepository _userRepository;

    public StatisticsReportServices(IArticleRepository articleRepository, IUserRepository userRepository)
    {
        _articleRepository = articleRepository;
        _userRepository = userRepository;
    }

    public async Task<ArticleDashboardDto> GetArticlesReportBy(int userId)
    {
        var user = await _userRepository.FindByIdAsync(userId) ?? 
            throw new KeyNotFoundException("Not found user with Id "+ userId);
        

        var now = DateTime.UtcNow;
        var sixMonthsAgo = now.AddMonths(-5);

        var articles = _articleRepository.GetAllBy<Article>(a => a.AuthorId == userId,includeSplitQuery: true
            , a => a.Category, a => a.Author);
        //.Where(a => a.PublishedAt != null && a.PublishedAt >= sixMonthsAgo)

        // 1. Tổng số bài theo status
        var total = await articles.CountAsync();
        var draft = await articles.CountAsync(a => a.Status == ArticleStatus.Draft.ToString());
        var published = await articles.CountAsync(a => a.Status == ArticleStatus.Published.ToString());
        var pending = await articles.CountAsync(a => a.Status == ArticleStatus.Pending.ToString());
        var rejected = await articles.CountAsync(a => a.Status == ArticleStatus.Rejected.ToString());


        // 2. Số bài đã publish theo từng tháng 6 tháng gần nhất
        var monthly = await articles
            .Where(a => a.PublishedAt != null && a.PublishedAt >= sixMonthsAgo)
            .GroupBy(a => new { a.PublishedAt.Value.Year, a.PublishedAt.Value.Month })
            .Select(g => new {
                Year = g.Key.Year,
                Month = g.Key.Month,
                Count = g.Count()
            })
            .OrderBy(m => m.Month)
            .ToListAsync();
        var monthlyResult = monthly
            .Select(m => new MonthlyCount
            {
                Month = $"{m.Year:D4}-{m.Month:D2}", // ✅ xử lý trong bộ nhớ
                Count = m.Count
            })
            .OrderBy(m => m.Month)
            .ToList();
        // Điền các tháng thiếu với count = 0
        for (int i = 0; i < 6; i++)
        {
            var month = sixMonthsAgo.AddMonths(i);
            var key = $"{month.Year:D4}-{month.Month:D2}";
            if (!monthlyResult.Any(m => m.Month == key))
                monthlyResult.Add(new MonthlyCount { Month = key, Count = 0 });
        }
        monthlyResult = [.. monthlyResult.OrderBy(m => m.Month)];

        // 3. Top 5 bài nhiều view nhất
        var top5 = await articles
            .OrderByDescending(a => a.ViewCount ?? 0)
            .Take(5)
            .Select(a => new TopArticle
            {
                Id = a.Id,
                Title = a.Title,
                ViewCount = a.ViewCount ?? 0
            })
            .ToListAsync();

        // 4. Thống kê theo category
        var byCat = await articles
            .Where(a => a.Category != null)
            .GroupBy(a => new { a.CategoryId, a.Category!.Name })
            .Select(g => new CategoryCount
            {
                CategoryId = g.Key.CategoryId!.Value,
                CategoryName = g.Key.Name ?? "",
                Count = g.Count()
            })
            .ToListAsync();

        var totalViews = await articles.SumAsync(a => a.ViewCount ?? 0);
        var totalComments = await articles.SelectMany(a => a.Comments).CountAsync();

        var totalLikes = await articles.SelectMany(a => a.ArticleReactions)
            .CountAsync(r => r.Type == ReactionType.Like.ToString());

        var totalShares = await articles.SelectMany(a => a.ArticleReactions)
            .CountAsync(r => r.Type == ReactionType.Share.ToString());
        var totalDislike = await articles.SelectMany(a => a.ArticleReactions)
            .CountAsync(r => r.Type == ReactionType.Dislike.ToString());
        var dto = new ArticleDashboardDto
        {
            TotalArticles = total,
            DraftArticles = draft,
            TotalPublishedArticles = published,
            PendingApprovalArticles = pending,
            RejectedArticles = rejected,
            MonthlyPublications = monthlyResult,
            TopViewedArticles = top5,
            ArticlesByCategory = byCat,

            TotalViews = totalViews,
            TotalComments = totalComments,
            TotalLikes = totalLikes,
            TotalShares = totalShares,
            TotalDislike = totalDislike,
        };
        return dto;
    }
}
