using Domain;
using Mediator;

namespace UseCases.Login;

public record LoginRequest(string Login, string Password) : IRequest<Result<LoginResponse>>;
