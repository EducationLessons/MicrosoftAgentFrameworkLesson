using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_06_ChatOptions;

public static class DefaultOptions
{
    private const string HelpDeskClient = "help-desk";

    // Registers a second client: the normal one, plus default options for every call.
    public static void AddClient(IServiceCollection services)
    {
        services.AddKeyedChatClient(HelpDeskClient, provider => provider.GetRequiredService<IChatClient>())
            .ConfigureOptions(SetDefaults);
    }

    // ??= sets a value only when the call did not set it.
    private static void SetDefaults(ChatOptions options)
    {
        options.Instructions ??= "You are an IT help desk assistant. Answer in at most three short sentences.";
        options.MaxOutputTokens ??= 1000;
        options.Reasoning ??= new ReasoningOptions { Effort = ReasoningEffort.Low };
    }

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/default-options", AskAsync);
    }

    private static async Task<DefaultOptionsResponse> AskAsync(
        string question, string? instructions, [FromKeyedServices(HelpDeskClient)] IChatClient chatClient, CancellationToken cancellationToken)
    {
        // Only the instructions can come from the call. The other options use the defaults.
        var options = new ChatOptions { Instructions = instructions };

        ChatResponse response = await chatClient.GetResponseAsync(question, options, cancellationToken);

        return new DefaultOptionsResponse(response.Text);
    }
}

public record DefaultOptionsResponse(string Answer);
