// SQL Server'daki yardım makalesi tablosunu, vektör sütunuyla birlikte EF Core için tanımlar.

using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.Data.SqlTypes;
using Microsoft.EntityFrameworkCore;

namespace Part1.ExtensionsAI.Api.Lessons.L1_15_EmbeddingsSemanticSearch.SqlServer;

public class HelpCenterContext(DbContextOptions<HelpCenterContext> options) : DbContext(options)
{
    public DbSet<SavedArticle> Articles => Set<SavedArticle>();
}

public class SavedArticle
{
    public int Id { get; init; }

    public string Title { get; init; } = "";

    public string Text { get; init; } = "";

    // 1536, embedding modelimizden gelen vektörlerin uzunluğudur.
    [Column(TypeName = "vector(1536)")]
    public SqlVector<float> Embedding { get; init; }
}
