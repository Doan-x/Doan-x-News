using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ReadNewsApp.Models;
using ReadNewsApp.Models.Request;
using ReadNewsApp.Services;
using System.Reflection;
using System.Security.Claims;
using System.Text.Json;
using System.Threading.Tasks;

namespace ReadNewsApp.Controllers;

[Authorize]
public class PosterController : Controller
{
    private readonly ApiService _apiService;
    public PosterController(ApiService apiService)
    {
        _apiService = apiService;
    }
    [HttpGet]
    public async Task<IActionResult> AddNews(int? articleId)
    {
        // Lấy danh sách category từ API
        var categories = new List<Category>();
        var response = await _apiService.GetAsync("odata/Categories/get");
        if (response.IsSuccessStatusCode)
        {
            var json = await response.Content.ReadAsStringAsync();
            categories = JsonSerializer.Deserialize<List<Category>>(json) ?? new List<Category>();
        }
        var model = new CreateArticleViewModel
        {
            CategoryItems = categories.Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name }),
            StatusItems = new List<SelectListItem> {
                new SelectListItem { Value = "Draft", Text = "Draft" },
                new SelectListItem { Value = "Published", Text = "Published" }
            }
        };

        if(articleId != null )
        {
            // Nếu có articleId, lấy thông tin bài viết từ API
            var articleResponse = await _apiService.GetAsync($"api/article/{articleId}");
            if (articleResponse.IsSuccessStatusCode)
            {
                var article = await articleResponse.Content.ReadFromJsonAsync<ArticleResponse>();
                if (article != null)
                {
                    model.ArticleId = article.ArticleId;
                    model.Title = article.Title;
                    model.Contents = article.Contents;
                    model.CategoryId = (int) article.Category?.Id;
                    model.Summary = article.Summary;
                    model.Thumbnail = article.Thumbnail;
                    model.Status = article.Status;
                    model.Tags = article.TagResponses.Select(t => t.Name).ToList();
                }
            }
        }
        return View(model);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddNews(CreateArticleViewModel model, int? articleId)
    {
        if(model.Status == ArticleStatus.Published.ToString())
        {
            model.Status = ArticleStatus.Pending.ToString();
        }

        if (!ModelState.IsValid)
        {
            // Lấy lại danh sách category/status nếu cần
            var categories = new List<Category>();
            var response = await _apiService.GetAsync("odata/Categories/get");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                categories = JsonSerializer.Deserialize<List<Category>>(json) ?? new List<Category>();
            }
            model.CategoryItems = categories.Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name });
            model.StatusItems = new List<SelectListItem> {
                new SelectListItem { Value = "Draft", Text = "Draft" },
                new SelectListItem { Value = "Published", Text = "Published" }
            };
            return View(model);
        }
        // Gán Author
        var authorId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        // Parse tags từ input
        if (!string.IsNullOrWhiteSpace(model.TagsInput))
        {
            model.Tags = [.. model.TagsInput.Split(',')];
        }
        model.AuthorId = authorId;

        HttpResponseMessage responsePost;
        string successfulMessage = "";
        string errorMessage = "";

        if (articleId != null)
        {
            responsePost = await _apiService.PostAsync<CreateArticleViewModel>($"api/article/{articleId}", model);

            successfulMessage = "cập nhật bài viết thành công!";
            errorMessage = "Có lỗi xảy ra khi cập nhật bài viết.";
        }
        else
        {
            responsePost = await _apiService.PostAsync<CreateArticleViewModel>("api/article", model);
            successfulMessage = "Tạo bài viết thành công!";
            errorMessage = "Có lỗi xảy ra khi tạo bài viết.";
        }
        if (responsePost.IsSuccessStatusCode)
        {
            TempData["SuccessMessage"] =successfulMessage;
            return RedirectToAction("ListNews");
        }
        else
        {
            ModelState.AddModelError("", errorMessage);
            // Lấy lại danh sách category/status nếu cần
            var categories = new List<Category>();
            var response = await _apiService.GetAsync("odata/Categories/get");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                categories = JsonSerializer.Deserialize<List<Category>>(json) ?? new List<Category>();
            }
            model.CategoryItems = categories.Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name });
            model.StatusItems = new List<SelectListItem> {
                new SelectListItem { Value = "Draft", Text = "Draft" },
                new SelectListItem { Value = "Published", Text = "Published" }
            };
            return View(model);
        }
    }
    public async Task<IActionResult> Index()
    {
        try
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var response  = await _apiService.GetAsync($"api/Article/dashboard/{userId}");

            if (response.IsSuccessStatusCode)
            {
                var dashboardModel = await response.Content.ReadFromJsonAsync<DashboardViewModel>();
                return View(dashboardModel);
            }
        }
        catch (Exception)
        {
            return RedirectToAction("Privacy", "Home");
        }
        return RedirectToAction("Privacy", "Home");
    }
    public async Task<IActionResult> ListNews(int? categoryId,string? search, DateOnly? dateFrom, DateOnly? dateTo, string? status)
    {
        try
        {
            var categories = new List<Category>();
            var responseCategories = await _apiService.GetAsync("odata/Categories/get");
            if (responseCategories.IsSuccessStatusCode)
            {
                var json = await responseCategories.Content.ReadAsStringAsync();
                categories = JsonSerializer.Deserialize<List<Category>>(json) ?? new List<Category>();
            }
            ViewBag.Categories = categories;

            // Truyền lại giá trị filter cho View
            ViewBag.SelectedCategoryId = categoryId;
            ViewBag.Search = search;
            ViewBag.Status = status;

            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var filterParts = new List<string>();

            if (categoryId.HasValue)
                filterParts.Add($"category/id eq {categoryId.Value}");

            if (!string.IsNullOrWhiteSpace(search))
                filterParts.Add($"contains(Title,'{search.Replace("'", "''")}') or contains(Contents,'{search.Replace("'", "''")}')");

            if (!string.IsNullOrWhiteSpace(status))
                filterParts.Add($"Status eq '{status.Replace("'", "''")}'");

            // Gộp các filter
            var queryParams = new List<string>();
            if (filterParts.Any())
                queryParams.Add($"$filter={string.Join(" and ", filterParts)}");

            // Gộp query string
            var queryString = string.Join("&", queryParams);

            // Final URL
            var url = $"odata/articles/author/{userId}";
            if (!string.IsNullOrEmpty(queryString))
                url += "?" + queryString;

            // Gửi request đến API
            var response = await _apiService.GetAsync(url);

            if (response.IsSuccessStatusCode)
            {
                var articles = await response.Content.ReadFromJsonAsync<List<ArticleResponse>>();
                return View(articles);
            }
        }
        catch (Exception)
        {
            return RedirectToAction("Index", "Home");
        }
        return RedirectToAction("Index", "Home");
    }

    public async Task<IActionResult> DeleteArticle(int articleId)
    {
        if (articleId == 0)
        {
            TempData["ErrorMessage"] = "ID bài viết không hợp lệ.";
            return RedirectToAction("ListNews");
        }

        var response = await _apiService.DeleteAsync($"api/Article/{articleId}");
        
        if (response.IsSuccessStatusCode)
        {
            TempData["SuccessMessage"] = "Xóa bài viết thành công.";
        }
        else
        {
            var errorContent = await response.Content.ReadFromJsonAsync<ErrorResponse>();
            TempData["ErrorMessage"] = errorContent?.Message ?? "Xóa bài viết thất bại. Hãy thử lại sau";
        }

        return RedirectToAction("ListNews");
    }


    
}
