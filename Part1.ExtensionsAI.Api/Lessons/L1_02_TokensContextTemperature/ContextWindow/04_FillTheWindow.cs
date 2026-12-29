// Mesajlar modelin context window'una sığmadığında ne olduğunu gösterir.

using System.ClientModel;
using OpenAI;
using OpenAI.Chat;

namespace Part1.ExtensionsAI.Api.Lessons.L1_02_TokensContextTemperature.ContextWindow;

public static class FillTheWindow
{
    // Bu modelin context window'u 1,050,000 token'dır.
    private const string Model = "openai/gpt-6-luna";
    private const int Words = 1_100_000;

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/fill-the-window", FillAsync);
    }

    private async static Task<IResult> FillAsync(OpenAIClient openRouterClient, CancellationToken cancellationToken)
    {
        string tooLong = string.Join(' ', Enumerable.Repeat("hello", Words));

        try
        {
            ChatCompletion completion = await openRouterClient
                .GetChatClient(Model)
                .CompleteChatAsync([new UserChatMessage(tooLong)], cancellationToken: cancellationToken);

            return Results.Ok(new FillTheWindowResponse(completion.Usage.InputTokenCount));
        }
        catch (ClientResultException exception) when (exception.Status == StatusCodes.Status400BadRequest)
        {
            // Mesajlar context window'a sığmıyor.
            return Results.Problem(exception.Message, statusCode: StatusCodes.Status400BadRequest);
        }
    }
}

public record FillTheWindowResponse(int InputTokens);
