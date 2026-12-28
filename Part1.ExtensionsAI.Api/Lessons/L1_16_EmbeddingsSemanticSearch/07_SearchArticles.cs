using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_16_EmbeddingsSemanticSearch;

public static class SearchArticles
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/search-articles", SearchAsync);
    }

    private static async Task<IResult> SearchAsync(string query, ArticleIndex index, [FromKeyedServices("embeddings")] IEmbeddingGenerator<string, Embedding<float>> generator, CancellationToken cancellationToken, float minimumScore = 0)
    {
        if (index.Items.Count == 0)
        {
            return Results.Problem("The index is empty. Call POST /1-16/index-articles first.", statusCode: StatusCodes.Status409Conflict);
        }

        // Only the query goes to the model. The vectors of the articles are already in the index.
        ReadOnlyMemory<float> queryVector = await generator.GenerateVectorAsync(query, cancellationToken: cancellationToken);

        return Results.Ok(index.Search(queryVector).Where(hit => hit.Score >= minimumScore).Take(3));
    }
}
