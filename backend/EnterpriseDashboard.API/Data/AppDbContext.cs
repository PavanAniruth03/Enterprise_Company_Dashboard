using Microsoft.EntityFrameworkCore;
using EnterpriseDashboard.Model;
using EnterpriseDashboard.Model;

namespace EnterpriseDashboard.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Products => Set<User>();
}