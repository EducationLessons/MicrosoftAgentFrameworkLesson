// Bir skill script'ini ancak onaydan sonra çalıştırır.

using System.Text.Json;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_14_AgentSkills;

public static class ScriptApproval
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/script-approval", RunAsync);
    }

    // 'approve', örneği kısa tutmak için bir kişinin kararının yerini tutar.
    private async static Task<ScriptApprovalResponse> RunAsync(string task, bool approve, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // Skill metni serbestçe yüklenir. run_skill_script için onay açık kalır: varsayılan budur.
        using var skills = new AgentSkillsProvider(
            [new ExpenseClaimSkill()],
            new AgentSkillsProviderOptions { DisableLoadSkillApproval = true, DisableReadSkillResourceApproval = true });

        AIAgent agent = chatClient
            .AsAIAgent(new ChatClientAgentOptions
            {
                Name = "OfficeAssistant",
                ChatOptions = new ChatOptions { Instructions = "Ofis işlerinde yardım et. Kısa cevap ver." },
                AIContextProviders = [skills]
            })
            .WithTelemetry();

        AgentSession session = await agent.CreateSessionAsync(cancellationToken);
        AgentResponse response = await agent.RunAsync(task, session, cancellationToken: cancellationToken);

        ToolApprovalRequestContent[] requests =
            [.. response.Messages.SelectMany(message => message.Contents).OfType<ToolApprovalRequestContent>()];
        string[] waitingCalls =
            [.. requests.Select(request => request.ToolCall).OfType<FunctionCallContent>().Select(call => $"{call.Name} {JsonSerializer.Serialize(call.Arguments)}")];

        // Script henüz çalışmadı. Karar aynı session'da ikinci bir çalıştırmayla gider.
        if (requests.Length > 0)
        {
            string? reason = approve ? null : "Kullanıcı bu çağrıyı reddetti. Yeniden deneme.";
            var decision = new ChatMessage(ChatRole.User, [.. requests.Select(request => request.CreateResponse(approve, reason))]);
            response = await agent.RunAsync(decision, session, cancellationToken: cancellationToken);
        }

        return new ScriptApprovalResponse(waitingCalls, response.Text, ExpenseClaimSkill.SubmittedClaims);
    }
}

public record ScriptApprovalResponse(string[] WaitingCalls, string Answer, string[] SubmittedClaims);
