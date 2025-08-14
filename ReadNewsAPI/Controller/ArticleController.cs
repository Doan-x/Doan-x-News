using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Results;
using Microsoft.OData;
using System.Security.Claims;
using System.Threading.Tasks;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ReadNewsAPI.Controller;

[Route("api/[controller]")]
[ApiController]
public class ArticleController : ControllerBase
{
    private readonly ILogger<ArticleController> _logger;
    private readonly IArticleService _articleService;
    private readonly IStatisticsReportServices _statisticsReportServices;
    public ArticleController(ILogger<ArticleController> logger, IArticleService articleService, IStatisticsReportServices statisticsReportServices)
    {
        _logger = logger;
        _articleService = articleService;
        _statisticsReportServices = statisticsReportServices;
    }
    [HttpGet("/odata/articles/category/{categoryId}")]
    [EnableQuery]
    public async Task<IActionResult> GetByCategory(int categoryId)
    {
        try
        {
            var articles = await _articleService.GetByCategoryAsync(categoryId);
            return Ok(articles);
        }
        catch (ArgumentNullException ex)
        {
            _logger.LogInformation(ex.Message);
            return BadRequest("Category Id is invalid");
        }
        catch (Exception ex)
        {
            _logger.LogInformation(ex.Message);
            return NotFound($"Not found articles with categoryId {categoryId}");
        }

    }
    [HttpGet("/odata/articles/author/{authorId}")]
    [EnableQuery]
    [Authorize(Policy = "AdminOrOwner")]
    public async Task<IActionResult> GetByAuthor(int authorId)
    {

        var articles = await _articleService.GetByAuthor(authorId);
        return Ok(articles);

    }


    // GET: api/<ArticleController>
    [HttpGet]
    [Route("/odata/Articles")]
    public async Task<IActionResult> Get(ODataQueryOptions<ArticleResponse> queryOptions)
    {
        try
        {
            var articleResponses = await _articleService.GetAllAsync();
            var queryable = articleResponses.AsQueryable();

            // Apply query options
            var filteredQuery = queryOptions.ApplyTo(queryable, ignoreQueryOptions: AllowedQueryOptions.Top | AllowedQueryOptions.Skip).Cast<ArticleResponse>();

            // Lấy total count
            var totalCount = filteredQuery.LongCount();

            var results = filteredQuery;
            if (queryOptions.Skip != null)
            {
                results = results.Skip(queryOptions.Skip.Value);
            }
            if (queryOptions.Top != null)
            {
                results = results.Take(queryOptions.Top.Value);
            }
            var pagination = new PageResult<ArticleResponse>(
                items: results,
                null, // next page link
                count: totalCount
            );
            return Ok(pagination);
        }
        catch (ODataException ex)
        {
            return BadRequest($"Invalid OData query: {ex.Message}");
        }
        catch (Exception ex)
        {
            // Log the exception (using a logging service)
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }


    // GET api/<ArticleController>/5
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var response = await _articleService.GetByIdAsync(id);
        if (response == null)
        {
            return NotFound($"Article with ID {id} not found.");
        }
        return Ok(response);
    }

    // POST api/<ArticleController>
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Post([FromBody] ArticleRequest request)
    {
        try
        {
            var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var articleId = await _articleService.AddAsync(request, int.Parse(userId!));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating article");
            return StatusCode(500, "An error occurred while creating the article.");
        }
        return Ok("Article created successfully.");
    }
    [HttpPost("{articleId}")]
    [Authorize]
    public async Task<IActionResult> Update([FromBody] ArticleRequest request, int articleId)
    {
        try
        {
            //var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            await _articleService.UpdateAsync(request, articleId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating article");
            return StatusCode(500, "An error occurred while creating the article.");
        }
        return Ok("Article update successfully.");
    }
    // PUT api/<ArticleController>/5
    [HttpPut("{id}")]
    [Authorize]
    public async Task<IActionResult> Put(int id,[FromQuery] string status)
    {
        if (!Enum.TryParse<ArticleStatus>(status, ignoreCase: true, out var parsedStatus))
        {
            return BadRequest("Invalid article status.");
        }

        await _articleService.UpdateStatus(id, status);
        return Ok($"Update article with id {id} successful");
    }


    [HttpGet("dashboard/{userId}")]
    [Authorize]
    public async Task<IActionResult> GetDashboard(int userId)
    {
        try
        {
            var articlesReport = await _statisticsReportServices.GetArticlesReportBy(userId);
            if (articlesReport == null)
            {
                return NotFound($"No report found for user with ID {userId}.");
            }
            return Ok(articlesReport);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving dashboard articles for user {UserId}", userId);
            return StatusCode(500, "An error occurred while retrieving the dashboard articles.");
        }
    }
    [HttpDelete ("{id}")]
    //[Authorize(Policy = "OwnerOnly")]
    public async Task<IActionResult> Delete(int id)
    {

            await _articleService.DeleteAsync(id);
            return Ok($"Article with ID {id} deleted successfully.");
    }
}
