using Microsoft.EntityFrameworkCore;

namespace Infrastructure;

public class UserDbConext(DbContextOptions<UserDbConext> options) : DbContext(options)
{
}