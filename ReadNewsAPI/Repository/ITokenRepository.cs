using ReadNewsAPI.Models;

namespace ReadNewsAPI.Repository
{
    public interface ITokenRepository : IGenericRepository<Token, int>
    {
        Task<Token?> IsValidOtp(int userId, string otp);
    }
}
