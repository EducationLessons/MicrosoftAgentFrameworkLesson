// Örnek graph'i Neo4j'ye yükler: node'lar, ilişkiler ve node metinleri için bir vector index.

using Microsoft.Extensions.AI;
using Neo4j.Driver;

namespace Part2.AgentFramework.Api.Lessons.L2_49_GraphRag;

public static class LoadGraph
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/load-graph", LoadAsync);
    }

    private async static Task<LoadGraphResponse> LoadAsync(
        IDriver driver,
        [FromKeyedServices("graph-embeddings")] IEmbeddingGenerator<string, Embedding<float>> generator,
        CancellationToken cancellationToken)
    {
        // Tüm metinlerin vektörleri tek bir çağrıyla oluşturulur.
        GeneratedEmbeddings<Embedding<float>> embeddings = await generator.GenerateAsync(ProjectGraph.Nodes.Select(node => node.Text), cancellationToken: cancellationToken);

        var nodes = ProjectGraph.Nodes.Zip(embeddings, (node, embedding) => new Dictionary<string, object>
        {
            ["label"] = node.Label, ["name"] = node.Name, ["text"] = node.Text, ["embedding"] = embedding.Vector.ToArray()
        });
        var relations = ProjectGraph.Relations.Select(relation => new Dictionary<string, object>
        {
            ["from"] = relation.From, ["type"] = relation.Type, ["to"] = relation.To
        });

        // Endpoint yeniden çağrılabilir: önce eski graph silinir.
        await driver.ExecutableQuery("MATCH (entry:Entry) DETACH DELETE entry").ExecuteAsync(cancellationToken);

        // Her node iki label alır: aranabilmesi için Entry, türü için Person, Project ya da Customer.
        await driver.ExecutableQuery("UNWIND $nodes AS row CREATE (:Entry:$(row.label) {name: row.name, text: row.text, embedding: row.embedding})")
            .WithParameters(new { nodes })
            .ExecuteAsync(cancellationToken);

        await driver.ExecutableQuery("UNWIND $relations AS row MATCH (from:Entry {name: row.from}), (to:Entry {name: row.to}) CREATE (from)-[:$(row.type)]->(to)")
            .WithParameters(new { relations })
            .ExecuteAsync(cancellationToken);

        // Index, Entry label'ı olan her node'un vektörünü kapsar. Boyut, embedding modelinin boyutuyla aynı olmalıdır.
        await driver.ExecutableQuery($"CREATE VECTOR INDEX {ProjectGraph.IndexName} IF NOT EXISTS FOR (entry:Entry) ON entry.embedding OPTIONS {{indexConfig: {{`vector.dimensions`: $dimensions, `vector.similarity_function`: 'cosine'}}}}")
            .WithParameters(new { dimensions = embeddings[0].Vector.Length })
            .ExecuteAsync(cancellationToken);

        // Index arka planda dolar. Hazır olana kadar bekle, yoksa ilk arama boş dönebilir.
        await driver.ExecutableQuery("CALL db.awaitIndexes(30)").ExecuteAsync(cancellationToken);

        return new LoadGraphResponse(ProjectGraph.Nodes.Length, ProjectGraph.Relations.Length, embeddings[0].Vector.Length);
    }
}

public record LoadGraphResponse(int Nodes, int Relations, int VectorDimensions);
