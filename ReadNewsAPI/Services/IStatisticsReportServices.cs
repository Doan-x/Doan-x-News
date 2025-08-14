namespace ReadNewsAPI.Services
{
    public interface IStatisticsReportServices
    {
        Task<ArticleDashboardDto> GetArticlesReportBy(int userId);
    }
}
