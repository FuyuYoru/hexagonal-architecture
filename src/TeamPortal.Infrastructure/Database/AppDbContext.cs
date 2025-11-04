using Microsoft.EntityFrameworkCore;
using TeamPortal.Application.Domain.Entities.User;
namespace TeamPortal.Infrastructure.Database;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
        Database.EnsureCreated();
    }

    public DbSet<User> Users { get; set; } = null!;
}