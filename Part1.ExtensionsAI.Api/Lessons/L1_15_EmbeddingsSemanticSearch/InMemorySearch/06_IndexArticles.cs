// Yardım makalelerinin vektörlerini bir kez oluşturur ve bellekteki arama index'ine kaydeder.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_15_EmbeddingsSemanticSearch.InMemorySearch;

public static class IndexArticles
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/index-articles", IndexAsync);
    }

    private async static Task<IndexArticlesResponse> IndexAsync(ArticleIndex index, [FromKeyedServices("embeddings")] IEmbeddingGenerator<string, Embedding<float>> generator, CancellationToken cancellationToken)
    {
        // Makalenin konusunu çoğu zaman en iyi başlık anlatır, bu yüzden metnin bir parçasıdır.
        IEnumerable<string> texts = HelpArticles.All.Select(article => $"{article.Title}. {article.Text}");

        GeneratedEmbeddings<Embedding<float>> embeddings = await generator.GenerateAsync(texts, cancellationToken: cancellationToken);

        // Her makaleyi vektörüyle birlikte sakla. Böylece aramalar vektörleri yeniden oluşturmak zorunda kalmaz.
        index.Items = [.. HelpArticles.All.Zip(embeddings, (article, embedding) => new IndexedArticle(article, embedding.Vector))];

        return new IndexArticlesResponse(index.Items.Count, embeddings.Usage?.InputTokenCount);
    }
}

public record IndexArticlesResponse(int Articles, long? InputTokens);
