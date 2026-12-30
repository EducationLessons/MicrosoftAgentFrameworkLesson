// Örneklerin ortak yanıt türü: hangi agent ne yaptı?

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_35_Handoff;

// Bir agent'ın yaptığı tek bir iş: bir tool çağırdı ya da müşteriye yazdı.
public record AgentStep(string? Agent, string Action)
{
    public static AgentStep[] From(AgentResponse response)
    {
        return
        [
            .. from message in response.Messages
               from content in message.Contents
               let action = Describe(content)
               where action is not null
               select new AgentStep(message.AuthorName, action)
        ];
    }

    // Bir agent hata verirse RunAsync exception fırlatmaz. Cevabın içinde bir ErrorContent gelir.
    public static bool HasError(AgentResponse response)
    {
        return response.Messages.SelectMany(message => message.Contents).OfType<ErrorContent>().Any();
    }

    public static string? Describe(AIContent content) => content switch
    {
        TextContent { Text.Length: > 0 } text => text.Text,
        FunctionCallContent call => $"çağırır: {call.Name}({string.Join(", ", call.Arguments?.Values ?? [])})",
        FunctionResultContent result => $"tool sonucu: {result.Result}",
        _ => null
    };
}
