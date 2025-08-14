namespace ReadNewsAPI.DTOs.Response;

public class ArticleDashboardDto
{
    public int TotalArticles { get; set; }
    public int TotalPublishedArticles { get; set; }
    public int PendingApprovalArticles { get; set; }
    public int RejectedArticles { get; set; }
    public int DraftArticles { get; set; }

    public ArticleResponse? MostViewedArticle { get; set; }
    public int TotalViews { get; set; }
    public int TotalComments { get; set; }
    public int TotalLikes { get; set; }
    public int TotalShares { get; set; }
    public List<ArticleResponse>? TopArticles { get; set; }
    // Số bài theo tháng (6 tháng gần nhất)
    public List<MonthlyCount> MonthlyPublications { get; set; } = new();

    // Top 5 bài nhiều view nhất
    public List<TopArticle> TopViewedArticles { get; set; } = new();

    // Thống kê theo category
    public List<CategoryCount> ArticlesByCategory { get; set; } = new();
    public int TotalDislike { get; internal set; }
}
public class MonthlyCount
{
    public string Month { get; set; }    // ví dụ "2025-03"
    public int Count { get; set; }
}

public class TopArticle
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public int ViewCount { get; set; }
}

public class CategoryCount
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = "";
    public int Count { get; set; }
}