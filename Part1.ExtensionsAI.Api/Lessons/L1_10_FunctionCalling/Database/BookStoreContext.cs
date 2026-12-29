// Kitap mağazasının EF Core DbContext'ini, tablosunu ve örnek kitaplarını tanımlar.

using Microsoft.EntityFrameworkCore;

namespace Part1.ExtensionsAI.Api.Lessons.L1_10_FunctionCalling.Database;

public class BookStoreContext(DbContextOptions<BookStoreContext> options) : DbContext(options)
{
    public DbSet<StoreBook> Books => Set<StoreBook>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Bu satırları EnsureCreated ekler (bkz. Lesson.cs).
        modelBuilder.Entity<StoreBook>().HasData(
            new StoreBook { Id = 1, Title = "Clean Code", Category = BookCategory.Software, Price = 35.99m, Stock = 4 },
            new StoreBook { Id = 2, Title = "Refactoring", Category = BookCategory.Software, Price = 38.00m, Stock = 0 },
            new StoreBook { Id = 3, Title = "Dune", Category = BookCategory.Novel, Price = 12.50m, Stock = 9 });
    }
}

public class StoreBook
{
    public int Id { get; set; }

    public string Title { get; set; } = "";

    public BookCategory Category { get; set; }

    public decimal Price { get; set; }

    public int Stock { get; set; }
}

public enum BookCategory
{
    Software,
    Novel
}
