// Kitap mağazasının veritabanını sorgulayan tool'ları tanımlar.

using System.ComponentModel;
using Microsoft.EntityFrameworkCore;

namespace Part1.ExtensionsAI.Api.Lessons.L1_10_FunctionCalling.Database;

// DbContext constructor'dan gelir. Model onu görmez; yalnızca metotların parametrelerini görür.
public class BookStoreTools(BookStoreContext db)
{
    [Description("Bir kategorideki kitapları ID, ad ve ABD doları cinsinden fiyatla döndürür.")]
    public async Task<BookSummary[]> GetBooks(BookCategory category, CancellationToken cancellationToken)
    {
        // Entity'nin tamamını değil, yalnızca modelin ihtiyaç duyduğu alanları döndür. Her alan token harcar.
        return await db.Books
            .Where(book => book.Category == category)
            .OrderBy(book => book.Id)
            .Select(book => new BookSummary(book.Id, book.Title, book.Price))
            .ToArrayAsync(cancellationToken);
    }

    [Description("Bir kitabın stok adedini döndürür; böyle bir kitap yoksa null döndürür.")]
    public async Task<int?> GetStock([Description("GetBooks'un döndürdüğü kitap ID'si")] int bookId, CancellationToken cancellationToken)
    {
        return await db.Books
            .Where(book => book.Id == bookId)
            .Select(book => (int?)book.Stock)
            .FirstOrDefaultAsync(cancellationToken);
    }
}

public record BookSummary(int Id, string Title, decimal Price);
