// Bir web cevabının aramalarını ve kaynaklarını gösterir.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_10_WebSearchCodeInterpreter;

public static class ShowSources
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/show-sources", AskAsync);
    }

    private async static Task<ShowSourcesResponse> AskAsync(
        string question, [FromKeyedServices(ResponsesChatClient.Key)] IChatClient chatClient, CancellationToken cancellationToken)
    {
        AIAgent agent = chatClient
            .AsAIAgent(
                name: "WebHelper",
                instructions: "Web'de arama yap, sonra en fazla üç kısa cümleyle cevap ver. Kaynaklarını belirt.",
                tools: [new HostedWebSearchTool()])
            .WithTelemetry();

        AgentResponse response = await agent.RunAsync(question, cancellationToken: cancellationToken);
        List<AIContent> contents = [.. response.Messages.SelectMany(message => message.Contents)];

        // Modelin arama motoruna yazdıkları.
        string[] searches = [.. contents.OfType<WebSearchToolCallContent>().SelectMany(call => call.Queries ?? [])];

        // Cevabın kaynak gösterdiği sayfalar. Metne annotation olarak eklenirler.
        WebSource[] sources =
        [
            .. contents.OfType<TextContent>()
                .SelectMany(text => text.Annotations ?? [])
                .OfType<CitationAnnotation>()
                .Select(citation => new WebSource(citation.Title, citation.Url))
                .Distinct()
        ];

        return new ShowSourcesResponse(response.Text, searches, sources);
    }
}

public record ShowSourcesResponse(string Answer, IReadOnlyList<string> Searches, IReadOnlyList<WebSource> Sources);

public record WebSource(string? Title, Uri? Url);
