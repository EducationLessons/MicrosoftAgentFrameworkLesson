using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.Data.SqlTypes;
using Microsoft.EntityFrameworkCore;

namespace Part1.ExtensionsAI.Api.Lessons.L1_18_HybridSearch;

public class SupportContext(DbContextOptions<SupportContext> options) : DbContext(options)
{
    public DbSet<Article> Articles => Set<Article>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // A full-text index lives in a catalog, and it needs the name of a unique index: here the primary key.
        modelBuilder.HasFullTextCatalog("SupportCatalog");
        modelBuilder.Entity<Article>()
            .HasFullTextIndex(article => new { article.Title, article.Body })
            .UseKeyIndex("PK_Articles")
            .UseCatalog("SupportCatalog");
    }
}

public class Article
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int Id { get; init; }

    public string Title { get; init; } = "";

    public string Body { get; init; } = "";

    // 1536 is the length of the vectors from our embedding model.
    [Column(TypeName = "vector(1536)")]
    public SqlVector<float> Embedding { get; init; }
}
