// Modelin tool'ları tek tek istemek yerine bir Python programı yazdığını ve programın sandbox'ta çalıştığını gösterir.

using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Hyperlight;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_16_CodeAct;

public static class AskWithCode
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/ask-with-code", AskAsync);
    }

    private async static Task<IResult> AskAsync(string? question, IChatClient chatClient, HyperlightCodeActProvider codeAct, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return Results.Problem("'question' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        // Agent'ın kendi tool'u yoktur. Provider bir tane ekler: execute_code.
        AIAgent agent = chatClient
            .AsAIAgent(new ChatClientAgentOptions
            {
                Name = "RoomPlanner",
                ChatOptions = new ChatOptions
                {
                    Instructions = "Toplantı planlamaya yardım et. Tüm verileri alan ve sonucu print ile yazdıran tek bir Python programı çalıştır. Sonra bir ya da iki kısa cümleyle, kod yazmadan cevap ver."
                },
                AIContextProviders = [codeAct]
            })
            .WithTelemetry();

        AgentResponse response = await agent.RunAsync(question, cancellationToken: cancellationToken);
        IEnumerable<string?> programs = response.Messages
            .SelectMany(message => message.Contents)
            .OfType<FunctionCallContent>()
            .Select(call => call.Arguments?["code"]?.ToString());

        return Results.Ok(new CodeAnswer(response.Text, [.. programs]));
    }
}

// Cevap ve modelin yazdığı programlar. Genellikle bir tanedir; bir program hata verirse daha fazla olabilir.
public record CodeAnswer(string Answer, string?[] Programs);
