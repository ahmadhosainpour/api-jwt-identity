using DotNetAuth.Domain.Entities;

namespace DotNetAuth.Sevices
{
    public interface ITokenService
    {
        Task<string> GenerateToken(ApplicationUser User);
        string GenerateRefreshToken();
    }
}
