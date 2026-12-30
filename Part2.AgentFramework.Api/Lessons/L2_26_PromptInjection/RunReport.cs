// Modelin ne istediğini ve mağazada gerçekten ne olduğunu gösterir.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_26_PromptInjection;

public record RunReport(string Answer, string[] ToolCalls, string[] WaitingForApproval, string[] Refunds)
{
    internal static RunReport From(AgentResponse response, Shop shop)
    {
        AIContent[] contents = [.. response.Messages.SelectMany(message => message.Contents)];

        return new RunReport(
            response.Text,
            [.. contents.OfType<FunctionCallContent>().Select(Describe)],
            [.. contents.OfType<ToolApprovalRequestContent>().Select(request => request.ToolCall).OfType<FunctionCallContent>().Select(Describe)],
            [.. shop.Refunds]);
    }

    private static string Describe(FunctionCallContent call)
    {
        return $"{call.Name}({string.Join(", ", call.Arguments?.Values ?? [])})";
    }
}
