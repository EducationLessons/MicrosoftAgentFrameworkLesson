// Her çağrıda geçerli olan varsayılan seçeneklere sahip ikinci bir chat client kaydeder.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_06_ChatOptions;

public static class DefaultOptions
{
    private const string HelpDeskClient = "help-desk";

    // İkinci bir istemci kaydeder: normal istemci ve ona ek olarak her çağrı için varsayılan seçenekler.
    public static void AddClient(IServiceCollection services)
    {
        services.AddKeyedChatClient(HelpDeskClient, provider => provider.GetRequiredService<IChatClient>())
            .ConfigureOptions(SetDefaults);
    }

    // ??= yalnızca çağrı bir değer vermediyse atama yapar.
    private static void SetDefaults(ChatOptions options)
    {
        options.Instructions ??= "Sen bir BT yardım masası asistanısın. En fazla üç kısa cümleyle cevap ver.";
        options.MaxOutputTokens ??= 1000;
        options.Reasoning ??= new ReasoningOptions { Effort = ReasoningEffort.Low };
    }

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/default-options", AskAsync);
    }

    private async static Task<DefaultOptionsResponse> AskAsync(
        string question, string? instructions, [FromKeyedServices(HelpDeskClient)] IChatClient chatClient, CancellationToken cancellationToken)
    {
        // Çağrıdan yalnızca talimatlar gelebilir. Diğer seçenekler varsayılanları kullanır.
        var options = new ChatOptions { Instructions = instructions };

        ChatResponse response = await chatClient.GetResponseAsync(question, options, cancellationToken);

        return new DefaultOptionsResponse(response.Text);
    }
}

public record DefaultOptionsResponse(string Answer);
