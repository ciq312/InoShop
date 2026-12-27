using Domain;
using Microsoft.EntityFrameworkCore;
using UseCases;

namespace Infrastructure;

public class UserDbConext(DbContextOptions<UserDbConext> options) : DbContext(options), IUnitOfWork
{
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<User> Users => Set<User>();

    Task IUnitOfWork.SaveChangesAsync(CancellationToken cancellationToken)
    {
        return SaveChangesAsync(cancellationToken);
    }
}