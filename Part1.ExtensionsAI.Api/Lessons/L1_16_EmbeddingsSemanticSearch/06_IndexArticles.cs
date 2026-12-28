using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_16_EmbeddingsSemanticSearch;

public static class IndexArticles
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/index-articles", IndexAsync);
    }

    private static async Task<IndexArticlesResponse> IndexAsync(ArticleIndex index, [FromKeyedServices("embeddings")] IEmbeddingGenerator<string, Embedding<float>> generator, CancellationToken cancellationToken)
    {
        // The title often says best what the article is about, so it is part of the text.
        IEnumerable<string> texts = HelpArticles.All.Select(article => $"{article.Title}. {article.Text}");

        GeneratedEmbeddings<Embedding<float>> embeddings = await generator.GenerateAsync(texts, cancellationToken: cancellationToken);

        // Keep every article together with its vector. Searches do not have to create them again.
        index.Items = [.. HelpArticles.All.Zip(embeddings, (article, embedding) => new IndexedArticle(article, embedding.Vector))];

        return new IndexArticlesResponse(index.Items.Count, embeddings.Usage?.InputTokenCount);
    }
}

public record IndexArticlesResponse(int Articles, long? InputTokens);
