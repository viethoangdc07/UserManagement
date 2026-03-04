using Microsoft.EntityFrameworkCore;
using UserManagementAPI.Domain.Entities;

namespace UserManagementAPI.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<User> Users => Set<User>();
}