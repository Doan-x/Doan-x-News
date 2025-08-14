
namespace ReadNewsApp.Controllers;

[Route("Article")]
public class ArticleController : Controller
{
    private readonly ApiService _fetchApi;
    private readonly ILogger<ArticleController> _logger;

    public ArticleController(ApiService fetchApi, ILogger<ArticleController> logger)
    {
        _fetchApi = fetchApi;
        _logger = logger;
    }

    [HttpGet]
    [Route("List/{categoryId?}")]
    public async Task<IActionResult> List([FromRoute]int? categoryId,[FromQuery] int pageIndex = 1,[FromQuery] int pageSize = 25)
    {
        try
        {

            var queryStringOdata = $"$top={pageSize}" +
                                $"&$count=true" +
                                $"&$skip={(pageIndex -1 ) * pageSize}" +
                                $"&$orderby=PublishedAt desc" +
                                $"&$filter=status eq 'Published'";

            Category? categorySelected = null;
            if (categoryId != null) { 

                queryStringOdata += $"&$filter=Category/Id eq {categoryId}";
                var responseCategory = await _fetchApi.GetAsync($"api/Categories/{categoryId}");
                if (responseCategory.IsSuccessStatusCode)
                {
                    categorySelected = await responseCategory.Content.ReadFromJsonAsync<Category>();

                }
                else { _logger.LogError("Failed to fetch category. Status code: {StatusCode}", responseCategory.StatusCode); }
            }
            var response = await _fetchApi.GetAsync(
                        $"odata/articles?{queryStringOdata}");

            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<Pagination<ArticleResponse>>();
                if (data != null && data.Items.Count > 0)
                {
                    return View(new ArticlesViewModel
                    {
                        Category = categorySelected,
                        Articles = data.Items,
                        PageIndex = pageIndex,
                        PageSize = pageSize,
                        TotalPage = (int)Math.Ceiling((double)data.Count / pageSize),
                    });
                }
            }
            else {                 _logger.LogError("Failed to fetch articles. Status code: {StatusCode}", response.StatusCode); }

        }
        catch (Exception err)
        {
            Console.WriteLine(err.Message);
            _logger.LogError(err, "Error fetching articles");

        }
        return View();
    }

    [HttpGet("Detail/{id}")]
    public async Task<IActionResult> Detail(int id)
    {
        try
        {
            var response  =  await _fetchApi.GetAsync($"api/Article/{id}");
            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<ArticleDetailResponse>();
                if (data != null) return View(data);
            }
            else { _logger.LogError("Failed to fetch articles. Status code: {StatusCode}", response.StatusCode); }
            
        }
        catch (Exception err)
        {
            Console.WriteLine(err.Message);
        }
        return View();

    }
}
public class ArticlesViewModel
{
    public Category? Category { get; set; }
    public List<ArticleResponse> Articles = [];
    public int PageIndex { get; set; }
    public int PageSize { get; set; }
    public int TotalPage { get; set; }
}
