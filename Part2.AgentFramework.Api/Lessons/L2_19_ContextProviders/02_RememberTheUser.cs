// Kullanıcının beslenme tercihini öğrenen ve provider'da değil, session'da saklayan bir context provider yazar.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_19_ContextProviders;

public static class RememberTheUser
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/remember-the-user", RunAsync);
    }

    private async static Task<RememberTheUserResponse> RunAsync(string introduction, string question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // Tek bir provider nesnesi iki kullanıcıya da hizmet eder.
        var memory = new DietMemory(chatClient);
        AIAgent agent = chatClient
            .AsAIAgent(new ChatClientAgentOptions
            {
                Name = "LunchAssistant",
                ChatOptions = new ChatOptions { Instructions = "Öğle yemeği konusunda yardım et. Tek bir kısa cümleyle cevap ver." },
                AIContextProviders = [memory]
            })
            .WithTelemetry();

        AgentSession first = await agent.CreateSessionAsync(cancellationToken);
        AgentSession second = await agent.CreateSessionAsync(cancellationToken);

        await agent.RunAsync(introduction, first, cancellationToken: cancellationToken);

        // Konuşma geçmişini siler. Bundan sonra tercihi yalnızca provider hatırlayabilir.
        agent.GetService<InMemoryChatHistoryProvider>()?.SetMessages(first, []);

        AgentResponse firstAnswer = await agent.RunAsync(question, first, cancellationToken: cancellationToken);
        AgentResponse secondAnswer = await agent.RunAsync(question, second, cancellationToken: cancellationToken);

        return new RememberTheUserResponse(
            new UserResult(memory.GetDiet(first), firstAnswer.Text),
            new UserResult(memory.GetDiet(second), secondAnswer.Text));
    }
}

public record RememberTheUserResponse(UserResult FirstUser, UserResult SecondUser);

public record UserResult(string? SavedDiet, string Answer);
