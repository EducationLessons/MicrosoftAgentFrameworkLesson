// Bir agent cevabını, harcadığı girdi token'larıyla birlikte taşıyan türü tanımlar.

using Microsoft.Agents.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_06_MultiModels;

public record ReceiptAnswer(string Answer, long? InputTokens)
{
    public static ReceiptAnswer From(AgentResponse response) => new(response.Text, response.Usage?.InputTokenCount);
}
