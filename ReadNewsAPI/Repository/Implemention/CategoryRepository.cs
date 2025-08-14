

namespace ReadNewsAPI.Repository.Implemention;

public class CategoryRepository(NewsDbContext context, ILogger<GenericInterfaceRepository<Category, int>> logger) : 
    GenericInterfaceRepository<Category, int>(context, logger), ICategoryRepository
{
}
