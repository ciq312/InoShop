using Domain;
using Mediator;

namespace UseCases.Login;

public class LoginHandler(
IPasswordHelper passwordHelper,
    IUserRepository userRepository,
    ITokenProvider tokenProvider,
    IUnitOfWork uow
    ) : IRequestHandler<LoginRequest, Result<LoginResponse>>
{
    public async ValueTask<Result<LoginResponse>> Handle(LoginRequest request, CancellationToken cancellationToken)
    {
        User? user = await userRepository.GetUserByLogin(request.Login);

        if (user is not { })
        {
            return Errors.UserNotFound(request.Login);
        }

        if (!passwordHelper.VerifyPassword(user, user.HashedPassword, request.Password))
        {
            return Errors.InvalidCredentials();
        }

        (string acessToken, string refreshToken) = tokenProvider.GenerateTokens(user);

        await uow.SaveChangesAsync(cancellationToken);

        return new LoginResponse(acessToken, refreshToken);
    }
}
