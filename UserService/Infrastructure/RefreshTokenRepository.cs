using Domain;
using UseCases;

namespace Infrastructure;

public class RefreshTokenRepository : ITokenRepository
{
    private readonly UserDbConext _context;

    public RefreshTokenRepository(UserDbConext dbContext)
    {
        _context = dbContext;
    }

    public void AddRefreshToken(RefreshToken refreshToken)
    {
        _context.RefreshTokens.Add(refreshToken);
    }
}