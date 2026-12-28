using System.Globalization;
using System.Numerics.Tensors;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_16_EmbeddingsSemanticSearch;

public static class SimilarityTable
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/similarity-table", CreateAsync);
    }

    // Send the parameter several times: ?text=first&text=second&text=third
    private static async Task<IResult> CreateAsync(string[] text, [FromKeyedServices("embeddings")] IEmbeddingGenerator<string, Embedding<float>> generator, CancellationToken cancellationToken)
    {
        if (text.Length < 2 || text.Any(string.IsNullOrWhiteSpace))
        {
            return Results.Problem("Send at least two 'text' query parameters.", statusCode: StatusCodes.Status400BadRequest);
        }

        // One vector for each text.
        GeneratedEmbeddings<Embedding<float>> embeddings = await generator.GenerateAsync(text, cancellationToken: cancellationToken);

        // One row for each text. It compares this text with all texts, also with itself.
        IEnumerable<string> rows = embeddings.Select((row, index) =>
        {
            IEnumerable<string> cells = embeddings.Select(column => Compare(row, column));
            return $"{index + 1} {string.Concat(cells)}   {text[index]}";
        });

        string header = "  " + string.Concat(Enumerable.Range(1, text.Length).Select(number => $"{number,6}"));

        return Results.Text(string.Join('\n', [header, .. rows]));
    }

    private static string Compare(Embedding<float> first, Embedding<float> second)
    {
        float similarity = TensorPrimitives.CosineSimilarity(first.Vector.Span, second.Vector.Span);
        return similarity.ToString("F2", CultureInfo.InvariantCulture).PadLeft(6);
    }
}
