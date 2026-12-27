using FluentValidation;

namespace UseCases.Login;

public class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.Login)
            .MinimumLength(4).WithMessage("Login is too short")
            .MaximumLength(64).WithMessage("Login is too long")
            .Matches("^[a-zA-Z]").WithMessage("Login should start with a letter")
            .Matches(".\\w+").WithMessage("Login should contain only latin letters and digits");
    }
}