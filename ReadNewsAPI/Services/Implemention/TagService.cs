using AutoMapper;
using ReadNewsAPI.DTOs.Response;
using ReadNewsAPI.Models;
using ReadNewsAPI.Services;

namespace ReadNewsAPI.Services.Implemention;

public class TagService: ITagService
{
    private readonly IGenericRepository<Tag, int> _repository;
    private readonly IMapper _mapper;

    public TagService(IGenericRepository<Tag, int> repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<int> AddAsync(string name)
    {
        if( await _repository.GetByAsync(t => t.Name == name) is null)
        {
            throw new Exception("Tag already exists.");
        }
        var tag = new Tag { Name = name };
        var result = await _repository.CreateAsync(tag);

        if (result)
        {
            await _repository.SaveChangesAsync();
            return tag.TagId;
        }
        else
        {
            throw new Exception("Failed to create tag.");
        }
    }

    public async Task DeleteAsync(int tag)
    {
        var entity = _repository.FindByIdAsync(tag).Result;
        if (entity is null)
        {
            throw new Exception("Tag not found.");
        }
        var result = await _repository.DeleteAsync(entity);
        if (!result)
        {
            throw new Exception("Failed to delete tag.");
        }
        await _repository.SaveChangesAsync();
        return;
    }

    public Task<IEnumerable<TagResponse>> GetAllAsync()
    {
        return _repository.GetAllAsync().ContinueWith(task => 
        {
            return task.Result.Select(t => _mapper.Map<TagResponse>(t));
        });
    }

    public async Task<TagResponse?> GetByIdAsync(int id)
    { 
       var tag = await _repository.FindByIdAsync(id);
        if (tag is null)
        {
            return null;
        }
        return _mapper.Map<TagResponse>(tag);
    }

    public async Task UpdateAsync(string name, int id)
    {
       var tag = await _repository.FindByIdAsync(id);
        if (tag is null)
        {
            throw new Exception("Tag not found.");
        }
        tag.Name = name;
        var result =  await _repository.UpdateAsync(tag);
        if (result)
        {
            throw new Exception("Failed to update tag.");
        }
        await _repository.SaveChangesAsync();
    }
}
