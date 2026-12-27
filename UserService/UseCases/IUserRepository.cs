using Domain;

namespace UseCases;

public interface IUserRepository
{
    Task<User?> GetUserByLogin(string login);
    void Add(User user);
}