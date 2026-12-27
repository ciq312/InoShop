namespace Domain;

public class User
{
    public Guid Id { get; private set; }
    public string Login { get; private set; }
    public string FirstName { get; private set; }
    public string? MiddleName { get; private set; }
    public string LastName { get; private set; }
    public string Email { get; private set; }
    public string HashedPassword { get; private set; }
    public ICollection<string> Roles { get; private set; }
    public bool IsEmailVerified { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public User(string login, string firstName, string? middleName, string lastName, string email, string hashedPassword, ICollection<string> roles)
    {
        Id = Guid.NewGuid();
        Login = login;
        FirstName = firstName;
        MiddleName = middleName;
        LastName = lastName;
        Email = email;
        HashedPassword = hashedPassword;
        Roles = roles;
    }
}
