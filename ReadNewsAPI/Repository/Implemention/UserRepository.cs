using ReadNewsAPI.DbContexts;
using ReadNewsAPI.Models;

namespace ReadNewsAPI.Repository.Implemention;

public class UserRepository : GenericInterfaceRepository<User, int>, IUserRepository
{
    public UserRepository(NewsDbContext context, ILogger<GenericInterfaceRepository<User, int>> logger) : base(context, logger)
    {
    }
    
}
