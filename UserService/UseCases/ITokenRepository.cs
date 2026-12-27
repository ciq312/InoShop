using Domain;

namespace UseCases;

public interface ITokenRepository
{
    void AddRefreshToken(RefreshToken refreshToken);
}