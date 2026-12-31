// "Her zaman onayla" kuralını gösterir: aynı tool bir daha sormaz, başka bir tool yine sorar.

using System.ComponentModel;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_09_ToolApproval;

public static class AlwaysApprove
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/always-approve", RunThreeTasksAsync);
    }

    private async static Task<IResult> RunThreeTasksAsync(
        string task, string sameTool, string otherTool, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // UseToolApproval, "her zaman onayla" kurallarını session'da tutan middleware'i ekler.
        AIAgent agent = RoomAgent.Create(chatClient).AsBuilder().UseToolApproval().Build();
        AgentSession session = await agent.CreateSessionAsync(cancellationToken);

        // Yalnızca bu çalıştırmalar için eklenen, onay gerektiren ikinci bir tool.
        var options = new ChatClientAgentRunOptions(
            new ChatOptions { Tools = [new ApprovalRequiredAIFunction(AIFunctionFactory.Create(SendInvitation))] });

        // 1. İlk rezervasyon her zamanki gibi onay ister.
        AgentResponse first = await agent.RunAsync(task, session, options, cancellationToken);
        ToolApprovalRequestContent? request = first.Messages.SelectMany(message => message.Contents).OfType<ToolApprovalRequestContent>().FirstOrDefault();
        if (request is null)
        {
            return Results.Problem("Model onay gerektiren bir tool istemedi. İlk görev bir rezervasyon olmalı.", statusCode: StatusCodes.Status400BadRequest);
        }

        // 2. Kişi "bu tool'u her zaman onayla" der. Kural, tool'un adıyla bu session'a yazılır.
        var decision = new ChatMessage(ChatRole.User, [request.CreateAlwaysApproveToolResponse()]);
        AgentResponse approved = await agent.RunAsync(decision, session, options, cancellationToken);

        // 3. Aynı tool, başka bir oda: kural eşleşir ve kimseye sorulmaz.
        AgentResponse second = await agent.RunAsync(sameTool, session, options, cancellationToken);

        // 4. Başka bir tool: onun için kural yok, bu yüzden yine onay ister.
        AgentResponse third = await agent.RunAsync(otherTool, session, options, cancellationToken);

        return Results.Ok(new AlwaysApproveResponse(
            WaitingTools(first), approved.Text, WaitingTools(second), second.Text, WaitingTools(third), RoomAgent.ListFreeRooms()));
    }

    // Yanıtta karar bekleyen tool çağrılarının adları. Boşsa kimseye sorulmamıştır.
    private static string[] WaitingTools(AgentResponse response)
    {
        return [.. response.Messages.SelectMany(message => message.Contents).OfType<ToolApprovalRequestContent>()
            .Select(request => request.ToolCall).OfType<FunctionCallContent>().Select(call => call.Name)];
    }

    // Gerçek değildir: hiçbir e-posta göndermez.
    [Description("Bir toplantı odası için davet e-postası gönderir.")]
    private static string SendInvitation(string room, string email)
    {
        return $"{room} odası için {email} adresine davet gönderildi.";
    }
}

public record AlwaysApproveResponse(
    string[] FirstTaskAsksFor, string AfterAlwaysApprove, string[] SameToolAsksFor, string SameToolAnswer, string[] OtherToolAsksFor, string[] FreeRooms);
