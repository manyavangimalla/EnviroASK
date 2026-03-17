using EnviroAsk.API.Models;
using Microsoft.EntityFrameworkCore;

namespace EnviroAsk.API.Data;

public class EnviroAskDbContext : DbContext
{
    public EnviroAskDbContext(DbContextOptions<EnviroAskDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Document> Documents => Set<Document>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(e =>
        {
            e.HasIndex(u => u.Email).IsUnique();
        });
    }
}
