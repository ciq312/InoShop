using Domain;
using Microsoft.EntityFrameworkCore;
using UseCases;

namespace Infrastructure;

public class UserRepository : IUserRepository
{
    private readonly UserDbConext _context;

    public UserRepository(UserDbConext conext)
    {
        _context = conext;
    }
    public void Add(User user)
    {
        _context.Add(user);
    }

    public Task<User?> GetUserByLogin(string login) => _context.Users.FirstOrDefaultAsync(u => u.Login == login);
}