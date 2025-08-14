using ReadNewsAPI.DTOs.Request;
using ReadNewsAPI.DTOs.Response;

namespace ReadNewsAPI.Services;

public interface ICategoryService
{
    Task<int> AddAsync(CategoryRequest category);
    Task DeleteAsync(int categoryId);
    Task UpdateAsync(CategoryRequest category, int categoryId);
    Task<IEnumerable<CategoryResponse>> GetAllAsync();
    Task<CategoryResponse?> GetByIdAsync(int id);
}
