using Microsoft.EntityFrameworkCore;

namespace MAF.API.Data;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string Category { get; set; } = default!;
    public decimal Price { get; set; }
    public int Stock { get; set; }
}

public class ChatMessageEntity
{
    public int Id { get; set; }
    public string SessionId { get; set; } = default!;
    public string Role { get; set; } = default!; // user / assistant
    public string Content { get; set; } = default!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ChatMessageEntity> ChatMessages => Set<ChatMessageEntity>();
}
