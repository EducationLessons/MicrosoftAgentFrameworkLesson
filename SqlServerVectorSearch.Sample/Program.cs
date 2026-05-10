using Microsoft.Data.SqlTypes;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SqlServerVectorSearch.Sample.Data;
using SqlServerVectorSearch.Sample.Models;
using SqlServerVectorSearch.Sample.Services;

var configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: true)
    .AddEnvironmentVariables()
    .AddUserSecrets<Program>(optional: true)
    .Build();

var connectionString =
    configuration.GetConnectionString("SqlServer")
    ?? throw new InvalidOperationException("ConnectionStrings:SqlServer is not configured.");

var azureOpenAiEndpoint   = configuration["AzureOpenAI:Endpoint"]   ?? throw new InvalidOperationException("AzureOpenAI:Endpoint missing.");
var azureOpenAiKey        = configuration["AzureOpenAI:ApiKey"]    ?? throw new InvalidOperationException("AzureOpenAI:ApiKey missing.");
var azureOpenAiDeployment = configuration["AzureOpenAI:EmbeddingDeployment"] ?? "text-embedding-ada-002";

var dbOptions = new DbContextOptionsBuilder<BloggingContext>()
    .UseSqlServer(connectionString)
    .Options;

await using var context = new BloggingContext(dbOptions);
using var embeddings = new EmbeddingService(azureOpenAiEndpoint, azureOpenAiKey, azureOpenAiDeployment);

await context.Database.EnsureCreatedAsync();

if (!await context.Blogs.AnyAsync())
{
    Console.WriteLine("Seeding sample blog posts with embeddings...");
    await SeedAsync(context, embeddings);
    Console.WriteLine("Seed complete.\n");
}

Console.Write("Search query: ");
var userQuery = Console.ReadLine();
if (string.IsNullOrWhiteSpace(userQuery))
{
    Console.WriteLine("No query supplied. Exiting.");
    return;
}

var queryVector = new SqlVector<float>(await embeddings.GenerateAsync(userQuery));

Console.WriteLine("\nTop 3 most similar blog posts (cosine distance):\n");

var topMatches = await context.Blogs
    .Select(b => new
    {
        b.Id,
        b.Title,
        b.Content,
        Distance = EF.Functions.VectorDistance("cosine", b.Embedding, queryVector)
    })
    .OrderBy(x => x.Distance)
    .Take(3)
    .ToListAsync();

foreach (var match in topMatches)
{
    Console.WriteLine($"[{match.Distance:F4}]  {match.Title}");
    Console.WriteLine($"        {match.Content}");
    Console.WriteLine();
}

static async Task SeedAsync(BloggingContext context, EmbeddingService embeddings)
{
    var posts = new (string Title, string Content)[]
    {
        ("Getting started with EF Core 10",
         "EF Core 10 introduces native vector search via SqlVector<float> and the VECTOR_DISTANCE function."),
        ("SQL Server 2025 vector data type",
         "SQL Server 2025 adds a first-class VECTOR(n) column type and ships built-in similarity functions."),
        ("Choosing a distance metric",
         "Cosine distance suits normalized text embeddings, Euclidean fits image embeddings, dot product is for unnormalized vectors."),
        ("Approximate vector search",
         "VECTOR_SEARCH and CREATE VECTOR INDEX deliver approximate nearest-neighbor search for large datasets, in preview today."),
        ("Cooking the perfect risotto",
         "Toast the rice, add warm stock one ladle at a time, and finish with butter and parmesan for the creamiest texture.")
    };

    foreach (var (title, content) in posts)
    {
        var vector = await embeddings.GenerateAsync($"{title}\n{content}");
        context.Blogs.Add(new Blog
        {
            Title     = title,
            Content   = content,
            Embedding = new SqlVector<float>(vector)
        });
    }

    await context.SaveChangesAsync();
}
