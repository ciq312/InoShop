namespace Domain;

public enum ErrorType { NotFound, Validation, Unauthorized, Forbidden, }

public record Error(string Id, ErrorType Type, string Description);

public static class Errors
{
    public static Error UserNotFound(string Login) => new("UserNotFound", ErrorType.NotFound, $"user {Login} was not found");
    public static Error InvalidCredentials() => new("InvalidCredentials", ErrorType.Unauthorized, "wrong login or password, try again");
}