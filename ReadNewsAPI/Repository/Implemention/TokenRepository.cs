using ReadNewsAPI.DbContexts;
using ReadNewsAPI.Models;
using System.Threading.Tasks;

namespace ReadNewsAPI.Repository.Implemention;

public class TokenRepository(NewsDbContext context, ILogger<GenericInterfaceRepository<Token, int>> logger)
    : GenericInterfaceRepository<Token, int>(context, logger), ITokenRepository
{
    public async Task<Token?> IsValidOtp(int userId, string otp)
    {
        return await Context.Tokens.FirstOrDefaultAsync(t => t.UserId == userId && t.TokenValue == otp && !t.IsUsed);
    }
}
