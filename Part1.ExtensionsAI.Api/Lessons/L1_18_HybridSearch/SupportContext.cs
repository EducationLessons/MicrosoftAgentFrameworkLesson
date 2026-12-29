// Makale tablosunu, full-text index'i ve vektör sütunuyla birlikte EF Core için tanımlar.

using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.Data.SqlTypes;
using Microsoft.EntityFrameworkCore;

namespace Part1.ExtensionsAI.Api.Lessons.L1_18_HybridSearch;

public class SupportContext(DbContextOptions<SupportContext> options) : DbContext(options)
{
    public DbSet<Article> Articles => Set<Article>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Full-text index bir catalog içinde yaşar ve benzersiz bir index'in adını gerektirir: burada primary key.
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

    // 1536, embedding modelimizden gelen vektörlerin uzunluğudur.
    [Column(TypeName = "vector(1536)")]
    public SqlVector<float> Embedding { get; init; }
}
