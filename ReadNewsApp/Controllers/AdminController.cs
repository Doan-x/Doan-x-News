using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text.Json;

namespace ReadNewsApp.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly ApiService _apiService;
    public AdminController(ApiService apiService)
    {
        _apiService = apiService;
    }
    public async Task<IActionResult> List(int? categoryId, string? search, DateOnly? dateFrom, DateOnly? dateTo, string? status, [FromQuery] int pageIndex = 1, [FromQuery] int pageSize = 10)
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
            ViewBag.DateFrom = dateFrom;
            ViewBag.DateTo = dateTo;

            var filterParts = new List<string>();

            // Filter theo trạng thái - chỉ lấy bài viết chưa được duyệt
            filterParts.Add("(Status eq 'Pending' or Status eq 'Rejected' or Status eq 'NeedRevision')");

            if (categoryId.HasValue)
                filterParts.Add($"category/id eq {categoryId.Value}");

            if (!string.IsNullOrWhiteSpace(search))
                filterParts.Add($"contains(Title,'{search.Replace("'", "''")}') or contains(Contents,'{search.Replace("'", "''")}')");

            if (!string.IsNullOrWhiteSpace(status))
                filterParts.Add($"Status eq '{status.Replace("'", "''")}'");

            if (dateFrom.HasValue)
                filterParts.Add($"PublishedAt ge {dateFrom.Value:yyyy-MM-dd}");

            if (dateTo.HasValue)
                filterParts.Add($"PublishedAt le {dateTo.Value:yyyy-MM-dd}");

            // Gộp các filter
            var queryParams = new List<string>();
            if (filterParts.Any())
                queryParams.Add($"$filter={string.Join(" and ", filterParts)}");

            // Thêm sắp xếp theo thời gian gửi duyệt (mới nhất trước)
            queryParams.Add("$orderby=PublishedAt desc");

            // Thêm phân trang
            queryParams.Add($"$top={pageSize}");
            queryParams.Add("$count=true");
            queryParams.Add($"$skip={(pageIndex - 1) * pageSize}");

            // Gộp query string
            var queryString = string.Join("&", queryParams);

            // Final URL
            var url = $"odata/articles?{queryString}";

            // Gửi request đến API
            var response = await _apiService.GetAsync(url);

            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<Pagination<ArticleResponse>>();
                
                // Tính toán thông tin phân trang
                var totalPages = (int)Math.Ceiling((double)data.Count / pageSize);
                
                // Truyền thông tin phân trang vào ViewBag
                ViewBag.CurrentPage = pageIndex;
                ViewBag.PageSize = pageSize;
                ViewBag.TotalPages = totalPages;
                ViewBag.TotalCount = data.Count;
                ViewBag.HasPreviousPage = pageIndex > 1;
                ViewBag.HasNextPage = pageIndex < totalPages;
                
                return View(data);
            }
        }
        catch (Exception ex)
        {
            // Log exception if needed
            TempData["ErrorMessage"] = "Có lỗi xảy ra khi tải dữ liệu";
            return View(new Pagination<ArticleResponse>());
        }
        
        TempData["ErrorMessage"] = "Không thể kết nối đến server";
        return View(new Pagination<ArticleResponse>());
    }

    [HttpPost]
    public async Task<IActionResult> ApproveArticle(int id)
    {
        try
        {
            var response = await _apiService.PutAsync<object>($"api/Article/{id}?status={ArticleStatus.Published.ToString()}",null);
            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Đã duyệt bài viết thành công";
            }
            else
            {
                TempData["ErrorMessage"] = "Có lỗi xảy ra khi duyệt bài viết";
            }
        }
        catch (Exception)
        {
            TempData["ErrorMessage"] = "Có lỗi xảy ra khi duyệt bài viết";
        }
        
        return RedirectToAction("List");
    }

    [HttpPost]
    public async Task<IActionResult> RejectArticle(int id, [FromBody] RejectRequest request)
    {
        try
        {
            var response = await _apiService.PutAsync<object>($"api/Article/{id}?status={ArticleStatus.Rejected.ToString()}",null);
            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Đã từ chối bài viết thành công";
            }
            else
            {
                TempData["ErrorMessage"] = "Có lỗi xảy ra khi từ chối bài viết";
            }
        }
        catch (Exception)
        {
            TempData["ErrorMessage"] = "Có lỗi xảy ra khi từ chối bài viết";
        }
        
        return RedirectToAction("List");
    }

    [HttpPost]
    public async Task<IActionResult> RequestRevision(int id)
    {
        try
        {
            var response = await _apiService.PutAsync<object>($"api/Article/{id}/request-revision", null);
            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Đã yêu cầu chỉnh sửa bài viết thành công";
            }
            else
            {
                TempData["ErrorMessage"] = "Có lỗi xảy ra khi yêu cầu chỉnh sửa";
            }
        }
        catch (Exception)
        {
            TempData["ErrorMessage"] = "Có lỗi xảy ra khi yêu cầu chỉnh sửa";
        }
        
        return RedirectToAction("List");
    }
}

public class RejectRequest
{
    public string Reason { get; set; } = string.Empty;
}
