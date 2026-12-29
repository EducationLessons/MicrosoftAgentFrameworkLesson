// Modelin, EF Core DbContext kullanan tool'larla veritabanındaki bilgilere göre cevap vermesini sağlar.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_10_FunctionCalling.Database;

public static class ToolsWithDbContext
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/tools-with-db-context", AskAsync);
    }

    // BookStoreTools scoped'dur: her HTTP isteği kendi DbContext'ini alır ve istek bitince DbContext kapanır.
    private async static Task<ToolsWithDbContextResponse> AskAsync(string question, BookStoreTools tools, [FromKeyedServices("function-calling")] IChatClient chatClient, CancellationToken cancellationToken)
    {
        // Tool'ları istek içinde oluştur. Static bir listede tutarsan kapanmış bir DbContext kullanırsın.
        var options = new ChatOptions
        {
            Tools = [AIFunctionFactory.Create(tools.GetBooks), AIFunctionFactory.Create(tools.GetStock)]
        };

        // Aynı turdaki tool'lar varsayılan olarak sırayla çalışır. DbContext aynı anda iki sorgu çalıştıramaz,
        // bu yüzden bu tool'larla AllowConcurrentInvocation = true kullanma.
        ChatResponse response = await chatClient.GetResponseAsync(question, options, cancellationToken);

        return new ToolsWithDbContextResponse(response.Text, ToolRounds.Read(response));
    }
}

public record ToolsWithDbContextResponse(string Answer, string[] ToolRounds);
