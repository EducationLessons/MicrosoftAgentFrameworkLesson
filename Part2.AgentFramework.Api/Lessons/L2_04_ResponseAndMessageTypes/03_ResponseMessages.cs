using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_04_ResponseAndMessageTypes;

public static class ResponseMessages
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/response-messages", RunAsync);
    }

    private static async Task<ResponseMessagesResult> RunAsync(string question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // The agent gets one tool, so that the run has more than one step.
        AIAgent agent = chatClient
            .AsAIAgent(
                name: "ShopAssistant",
                instructions: "Answer in one short sentence. Use the tool to look up opening hours.",
                tools: [AIFunctionFactory.Create(GetOpeningHours)])
            .WithTelemetry();

        AgentResponse response = await agent.RunAsync(question, cancellationToken: cancellationToken);

        // Messages holds every step of the run. Text joins only the text parts.
        ResponseStep[] steps =
        [
            .. from message in response.Messages
               from content in message.Contents
               select new ResponseStep(message.Role.Value, message.AuthorName, content.GetType().Name, Describe(content))
        ];

        return new ResponseMessagesResult(response.Text, steps);
    }

    private static string GetOpeningHours(DayOfWeek day)
    {
        return day == DayOfWeek.Sunday ? "closed" : "09:00-18:00";
    }

    private static string? Describe(AIContent content)
    {
        return content switch
        {
            TextContent text => text.Text,
            FunctionCallContent call => $"{call.Name}({string.Join(", ", call.Arguments?.Values ?? [])})",
            FunctionResultContent result => result.Result?.ToString(),
            _ => null
        };
    }
}

public record ResponseMessagesResult(string Text, ResponseStep[] Steps);

public record ResponseStep(string Role, string? Author, string ContentType, string? Value);
