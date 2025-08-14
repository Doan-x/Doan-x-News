using System.Data;

namespace ReadNewsAPI.Services.Implemention;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repository;
    private readonly IMapper _mapper;

    public CategoryService(ICategoryRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<int> AddAsync(CategoryRequest category)
    {
        if(await _repository.GetByAsync(cat => cat.Name == category.Name) is not null)
        {
            throw new Exception("Category with the same name already exists.");
        }

        var categoryEntity = _mapper.Map<Category>(category);
        var result = await _repository.CreateAsync(categoryEntity);

        if (result)
        {
            await _repository.SaveChangesAsync();
            return categoryEntity.Id; // Assuming CategoryId is the primary key and auto-generated
        }
        else
        {
            throw new Exception("Failed to create category.");
        }

    }

    public async Task DeleteAsync(int categoryId)
    {
        var category = await _repository.FindByIdAsync(categoryId);
        if (category == null)
        {
            throw new Exception("Category not found.");
        }
        var result = await _repository.DeleteAsync(category);
        if (!result)
        {
            throw new Exception("Failed to delete category.");
        }
        await _repository.SaveChangesAsync();
    }

    public async Task<IEnumerable<CategoryResponse>> GetAllAsync()
    {
        var categories = await _repository.GetAllAsync();
        return categories.Select(c => _mapper.Map<CategoryResponse>(c));
            
    }

    public async Task<CategoryResponse?> GetByIdAsync(int id)
    {
        var category = await _repository.FindByIdAsync(id);
        return _mapper.Map<CategoryResponse?>(category);
    }

    public async Task UpdateAsync(CategoryRequest category, int categoryId)
    {
        var existingCategory = await _repository.FindByIdAsync(categoryId);
        if (existingCategory == null)
        {
            throw new ArgumentNullException("Category not found.");
        }
        if (await _repository.GetByAsync(cat => cat.Name == category.Name && cat.Id != categoryId) !=null)
        {
            throw new DuplicateNameException("Category with the same name already exists.");
        }

        existingCategory.Name = category.Name!;
        existingCategory.ParentId = category.ParentId;

       var result =  await _repository.UpdateAsync(existingCategory);
        if (result)
        {
            throw new Exception("Failed to update category.");
        }
        await _repository.SaveChangesAsync();
    }
}
