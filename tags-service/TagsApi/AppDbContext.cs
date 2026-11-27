using Microsoft.EntityFrameworkCore;

namespace TagsApi;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<Tag> Tags => Set<Tag>();
}