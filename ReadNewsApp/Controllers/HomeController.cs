using Microsoft.AspNetCore.Mvc;
using ReadNewsApp.Models;
using ReadNewsApp.Services;
using System.Collections.Generic;

namespace ReadNewsApp.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ApiService _fetchApi;

    public HomeController(ILogger<HomeController> logger, ApiService fetchApi)
    {
        _logger = logger;
        _fetchApi = fetchApi;
    }

    public async Task<IActionResult> Index()
    {

        try
        {
            var responsePopular = await _fetchApi.GetAsync(
                "odata/Articles?$orderby=ViewCount desc, PublishedAt desc &$top=11 &$filter=status eq 'Published'"
            );
            var responseLastest = await _fetchApi.GetAsync(
                "odata/Articles?$orderby=PublishedAt desc &$top=25 &$filter=status eq 'Published'"
            );
            if (!responsePopular.IsSuccessStatusCode || !responseLastest.IsSuccessStatusCode)
            {
                _logger.LogError("Failed to fetch articles. Status code: {StatusCode}", responsePopular.StatusCode);
                return View();
            }

            var listNewsPopular = await responsePopular.Content.ReadFromJsonAsync<Pagination<ArticleResponse>>();
            var listNewsLatest = await responseLastest.Content.ReadFromJsonAsync<Pagination<ArticleResponse>>();

            if (listNewsPopular == null || listNewsLatest == null)
            {
                _logger.LogError("Failed to deserialize articles data.");
                return View();
            }
            var homeview = new HomeViewModel()
            {
                TopArticle = listNewsPopular.Items?[0],
                PopularArticles = listNewsPopular.Items?[1..] ?? [],
                LatestPost = listNewsLatest.Items ?? []
            };
            return View(homeview);

        }
        catch (Exception err)
        {
            _logger.LogInformation(err.Message);
            return View();
        }
    }

    public IActionResult Privacy()
    {
        return View();
    }

}
public class HomeViewModel
{
    public ArticleResponse? TopArticle;
    public List<ArticleResponse> PopularArticles = [];
    public List<ArticleResponse> LatestPost = [];
}
