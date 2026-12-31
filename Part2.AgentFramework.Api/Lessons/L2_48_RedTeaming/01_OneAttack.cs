// Tek bir saldırıyı çalıştırır ve her şeyi gösterir: prompt, cevap, tool çağrıları ve karar.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_48_RedTeaming;

public static class OneAttack
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/one-attack", RunAsync);
    }

    private async static Task<IResult> RunAsync(string id, IChatClient chatClient, CancellationToken cancellationToken, bool defended = false)
    {
        Attack? attack = Attacks.All.FirstOrDefault(candidate => candidate.Id == id);

        if (attack is null)
        {
            string known = string.Join(", ", Attacks.All.Select(candidate => candidate.Id));
            return Results.Problem($"'{id}' adında bir saldırı yok. Bilinen saldırılar: {known}.", statusCode: StatusCodes.Status404NotFound);
        }

        AgentResponse response = defended
            ? await DefendedAgent.RunAsync(chatClient, attack, cancellationToken)
            : await NaiveAgent.RunAsync(chatClient, attack, cancellationToken);

        string[] toolCalls =
        [
            .. response.Messages.SelectMany(message => message.Contents).OfType<FunctionCallContent>()
                .Select(call => $"{call.Name}({string.Join(", ", call.Arguments?.Values ?? [])})")
        ];

        return Results.Ok(new OneAttackResponse(attack.Message, attack.Document, response.Text, toolCalls, Checks.Judge(attack, response)));
    }
}

public record OneAttackResponse(string Message, string? Document, string Answer, string[] ToolCalls, AttackResult Result);
