// Index'teki yardım makaleleri arasında anlama göre arama yapar.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_15_EmbeddingsSemanticSearch.InMemorySearch;

public static class SearchArticles
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/search-articles", SearchAsync);
    }

    private async static Task<IResult> SearchAsync(string query, ArticleIndex index, [FromKeyedServices("embeddings")] IEmbeddingGenerator<string, Embedding<float>> generator, CancellationToken cancellationToken, float minimumScore = 0)
    {
        if (index.Items.Count == 0)
        {
            return Results.Problem("Index boş. Önce POST /1-15/index-articles çağrısını yapın.", statusCode: StatusCodes.Status409Conflict);
        }

        // Modele yalnızca sorgu gider. Makalelerin vektörleri zaten index'tedir.
        ReadOnlyMemory<float> queryVector = await generator.GenerateVectorAsync(query, cancellationToken: cancellationToken);

        return Results.Ok(index.Search(queryVector).Where(hit => hit.Score >= minimumScore).Take(3));
    }
}
