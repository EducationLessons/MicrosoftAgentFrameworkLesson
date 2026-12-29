// Birkaç metnin birbirine benzerliğini bir tablo olarak gösterir.

using System.Globalization;
using System.Numerics.Tensors;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_15_EmbeddingsSemanticSearch.Basics;

public static class SimilarityTable
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/similarity-table", CreateAsync);
    }

    // Parametreyi birkaç kez gönderin: ?text=first&text=second&text=third
    private async static Task<IResult> CreateAsync(string[] text, [FromKeyedServices("embeddings")] IEmbeddingGenerator<string, Embedding<float>> generator, CancellationToken cancellationToken)
    {
        if (text.Length < 2 || text.Any(string.IsNullOrWhiteSpace))
        {
            return Results.Problem("En az iki 'text' sorgu parametresi gönderin.", statusCode: StatusCodes.Status400BadRequest);
        }

        // Her metin için bir vektör.
        GeneratedEmbeddings<Embedding<float>> embeddings = await generator.GenerateAsync(text, cancellationToken: cancellationToken);

        // Her metin için bir satır. Bu metni, kendisi dahil tüm metinlerle karşılaştırır.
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
