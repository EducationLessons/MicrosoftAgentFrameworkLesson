// Yardım makalelerini ve vektörlerini EF Core ile SQL Server 2025'e kaydeder.

using Microsoft.Data.SqlTypes;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_15_EmbeddingsSemanticSearch.SqlServer;

public static class SaveArticlesToSqlServer
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/sql-server/save-articles", SaveAsync);
    }

    private async static Task<SaveArticlesToSqlServerResponse> SaveAsync(HelpCenterContext helpCenter, [FromKeyedServices("embeddings")] IEmbeddingGenerator<string, Embedding<float>> generator, CancellationToken cancellationToken)
    {
        // Örnek için yeterli. Gerçek bir uygulama tablolarını migration'larla oluşturur.
        await helpCenter.Database.EnsureCreatedAsync(cancellationToken);
        await helpCenter.Articles.ExecuteDeleteAsync(cancellationToken);

        // Vektörleri veritabanı değil, model oluşturur. Hepsini tek çağrıda isteyin.
        IEnumerable<string> texts = HelpArticles.All.Select(article => $"{article.Title}. {article.Text}");
        GeneratedEmbeddings<Embedding<float>> embeddings = await generator.GenerateAsync(texts, cancellationToken: cancellationToken);

        // ArticleIndex'ten farkı: bu vektörler diskte durur, API yeniden başlasa da silinmez.
        helpCenter.Articles.AddRange(HelpArticles.All.Zip(embeddings, (article, embedding) => new SavedArticle
        {
            Title = article.Title,
            Text = article.Text,
            Embedding = new SqlVector<float>(embedding.Vector)
        }));

        int savedArticles = await helpCenter.SaveChangesAsync(cancellationToken);

        return new SaveArticlesToSqlServerResponse(savedArticles);
    }
}

public record SaveArticlesToSqlServerResponse(int SavedArticles);
