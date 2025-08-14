using ReadNewsAPI.DTOs.Response;

namespace ReadNewsAPI.Services
{
    public interface ITagService
    {
        Task<int> AddAsync(string name);
        Task DeleteAsync(int tag);
        Task UpdateAsync(string name, int id);
        Task<IEnumerable<TagResponse>> GetAllAsync();
        Task<TagResponse?> GetByIdAsync(int id);
    }
}
