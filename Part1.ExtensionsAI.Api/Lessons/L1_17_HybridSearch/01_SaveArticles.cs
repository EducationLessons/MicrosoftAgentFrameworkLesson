// Destek makalelerini, hem full-text hem vektör araması yapılabilecek şekilde SQL Server'a kaydeder.

using Microsoft.Data.SqlTypes;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_17_HybridSearch;

public static class SaveArticles
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/save-articles", SaveAsync);
    }

    private async static Task<SaveArticlesResponse> SaveAsync(SupportContext support, [FromKeyedServices("embeddings")] IEmbeddingGenerator<string, Embedding<float>> generator, CancellationToken cancellationToken)
    {
        // Tabloyu ve full-text index'ini oluşturur. Gerçek bir uygulama migration kullanır.
        await support.Database.EnsureCreatedAsync(cancellationToken);
        await support.Articles.ExecuteDeleteAsync(cancellationToken);

        // Vektör araması her makale için bir vektör gerektirir. Full-text araması yalnızca metni gerektirir.
        IEnumerable<string> texts = SampleArticles.All.Select(article => $"{article.Title}. {article.Body}");
        GeneratedEmbeddings<Embedding<float>> embeddings = await generator.GenerateAsync(texts, cancellationToken: cancellationToken);

        support.Articles.AddRange(SampleArticles.All.Zip(embeddings, (article, embedding) => new Article
        {
            Id = article.Id,
            Title = article.Title,
            Body = article.Body,
            Embedding = new SqlVector<float>(embedding.Vector)
        }));

        int savedArticles = await support.SaveChangesAsync(cancellationToken);

        return new SaveArticlesResponse(savedArticles);
    }
}

public record SaveArticlesResponse(int SavedArticles);
