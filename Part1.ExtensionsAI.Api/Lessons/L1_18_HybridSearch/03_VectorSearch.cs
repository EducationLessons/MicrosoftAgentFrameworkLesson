// Makaleleri, sorunun anlamına göre vektör mesafesiyle bulur.

using Microsoft.Data.SqlTypes;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_18_HybridSearch;

public static class VectorSearch
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/vector-search", SearchAsync);
    }

    private async static Task<List<VectorHit>> SearchAsync(string question, SupportContext support, [FromKeyedServices("embeddings")] IEmbeddingGenerator<string, Embedding<float>> generator, CancellationToken cancellationToken)
    {
        return await FindAsync(support, generator, question, top: 2, cancellationToken);
    }

    public async static Task<List<VectorHit>> FindAsync(SupportContext support, IEmbeddingGenerator<string, Embedding<float>> generator, string question, int top, CancellationToken cancellationToken)
    {
        var questionVector = new SqlVector<float>(await generator.GenerateVectorAsync(question, cancellationToken: cancellationToken));

        // Küçük mesafe benzer metin demektir, bu yüzden en küçük mesafe başta gelir.
        return await support.Articles
            .OrderBy(article => EF.Functions.VectorDistance("cosine", article.Embedding, questionVector))
            .Take(top)
            .Select(article => new VectorHit(article.Id, article.Title, EF.Functions.VectorDistance("cosine", article.Embedding, questionVector)))
            .ToListAsync(cancellationToken);
    }
}

public record VectorHit(int Id, string Title, double Distance);
