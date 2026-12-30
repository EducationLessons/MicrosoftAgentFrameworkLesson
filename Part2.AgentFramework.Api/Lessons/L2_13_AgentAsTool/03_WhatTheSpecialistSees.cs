// Uzmanın yalnızca argüman metnini gördüğünü ve bir session verilirse önceki çağrıları hatırladığını gösterir.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_13_AgentAsTool;

public static class WhatTheSpecialistSees
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/what-the-specialist-sees", CallTwiceAsync);
    }

    private async static Task<SpecialistMemory> CallTwiceAsync(string first, string second, IChatClient chatClient, CancellationToken cancellationToken)
    {
        AIAgent roomAgent = Specialists.CreateRoomAgent(chatClient);

        // Varsayılan: her çağrı yeni bir session ile, boş bir konuşmadan başlar.
        AIFunction withoutSession = roomAgent.AsAIFunction();

        // Bir session verilirse bu tool'un bütün çağrıları aynı konuşmayı paylaşır.
        AgentSession session = await roomAgent.CreateSessionAsync(cancellationToken);
        AIFunction withSession = roomAgent.AsAIFunction(session: session);

        return new SpecialistMemory(
            await CallBothAsync(withoutSession, first, second, cancellationToken),
            await CallBothAsync(withSession, first, second, cancellationToken));
    }

    // Tool'u, ana agent'ın yaptığı gibi çağırır: tek bir "query" metniyle.
    private async static Task<string?[]> CallBothAsync(AIFunction tool, string first, string second, CancellationToken cancellationToken)
    {
        object? firstAnswer = await tool.InvokeAsync(new AIFunctionArguments { ["query"] = first }, cancellationToken);
        object? secondAnswer = await tool.InvokeAsync(new AIFunctionArguments { ["query"] = second }, cancellationToken);

        return [firstAnswer?.ToString(), secondAnswer?.ToString()];
    }
}

public record SpecialistMemory(string?[] WithoutSession, string?[] WithSession);
