using Microsoft.Data.SqlTypes;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_18_HybridSearch;

public static class SaveArticles
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/save-articles", SaveAsync);
    }

    private static async Task<SaveArticlesResponse> SaveAsync(SupportContext support, [FromKeyedServices("embeddings")] IEmbeddingGenerator<string, Embedding<float>> generator, CancellationToken cancellationToken)
    {
        // Creates the table and its full-text index. A real app uses migrations.
        await support.Database.EnsureCreatedAsync(cancellationToken);
        await support.Articles.ExecuteDeleteAsync(cancellationToken);

        // The vector search needs a vector for each article. The full-text search needs only the text.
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
