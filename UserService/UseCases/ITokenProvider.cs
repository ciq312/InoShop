using Domain;

namespace UseCases;

public interface ITokenProvider
{
    (string AccessToken, string RefreshToken) GenerateTokens(User user);

}