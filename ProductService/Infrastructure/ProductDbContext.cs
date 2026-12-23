using Microsoft.EntityFrameworkCore;

namespace Infrastructure;

public class ProductDbContext(DbContextOptions<ProductDbContext> options) : DbContext(options)
{
}