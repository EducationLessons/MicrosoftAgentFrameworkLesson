// SQL Server'daki kitap tablosunu, vektör sütunuyla birlikte EF Core için tanımlar.

using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.Data.SqlTypes;
using Microsoft.EntityFrameworkCore;

namespace Part1.ExtensionsAI.Api.Lessons.L1_16_VectorDatabases.SqlServer;

public class LibraryContext(DbContextOptions<LibraryContext> options) : DbContext(options)
{
    public DbSet<Book> Books => Set<Book>();
}

public class Book
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int Id { get; set; }

    public string Title { get; set; } = "";

    public string Description { get; set; } = "";

    public int CopiesLeft { get; set; }

    // 1536, embedding modelimizden gelen vektörlerin uzunluğudur.
    [Column(TypeName = "vector(1536)")]
    public SqlVector<float> Embedding { get; set; }
}
