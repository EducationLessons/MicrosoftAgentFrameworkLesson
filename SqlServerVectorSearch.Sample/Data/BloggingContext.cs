using Microsoft.EntityFrameworkCore;
using SqlServerVectorSearch.Sample.Models;

namespace SqlServerVectorSearch.Sample.Data;

public class BloggingContext : DbContext
{
    public BloggingContext(DbContextOptions<BloggingContext> options)
        : base(options)
    {
    }

    public DbSet<Blog> Blogs => Set<Blog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Blog>(entity =>
        {
            entity.HasKey(b => b.Id);

            entity.Property(b => b.Embedding)
                  .HasColumnType("vector(1536)");
        });
    }
}
