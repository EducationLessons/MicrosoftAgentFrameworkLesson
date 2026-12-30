// Middleware sınıfındaki bir alanın bütün kullanıcılar arasında paylaşıldığını, aynı anda gelen iki müşteriyle gösterir.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_23_ScopeAndSharedState.SharedState;

public static class FieldSharedByAll
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/field-shared-by-all", CompareAsync);
    }

    private async static Task<FieldComparison> CompareAsync(string question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // Yanlış: tool, müşteriyi middleware nesnesinin alanından okur.
        var middleware = new RememberCustomerMiddleware();
        AIAgent wrongAgent = CreateAgent(chatClient, middleware.FindMyParcel)
            .AsBuilder()
            .Use(middleware.InvokeAsync)
            .Build()
            .WithTelemetry();

        // Doğru: tool, müşteriyi o anki çalıştırmadan okur.
        AIAgent rightAgent = CreateAgent(chatClient, FindMyParcel).WithTelemetry();

        return new FieldComparison(
            await AskTogetherAsync(wrongAgent, question, cancellationToken),
            await AskTogetherAsync(rightAgent, question, cancellationToken));
    }

    // Tek agent, aynı anda iki müşteri: bir web uygulamasındaki olağan durum.
    private async static Task<CustomerAnswers> AskTogetherAsync(AIAgent agent, string question, CancellationToken cancellationToken)
    {
        Task<AgentResponse> first = agent.RunAsync(question, options: new RunInfo { Customer = "Ayşe" }.ToRunOptions(), cancellationToken: cancellationToken);
        Task<AgentResponse> second = agent.RunAsync(question, options: new RunInfo { Customer = "Mehmet" }.ToRunOptions(), cancellationToken: cancellationToken);
        AgentResponse[] responses = await Task.WhenAll(first, second);

        return new CustomerAnswers(responses[0].Text, responses[1].Text);
    }

    private static ChatClientAgent CreateAgent(IChatClient chatClient, Func<string> findMyParcel)
    {
        return chatClient.AsAIAgent(
            name: "ParcelHelper",
            instructions: "Müşterinin kargo sorularını tek bir kısa cümleyle cevapla.",
            tools: [AIFunctionFactory.Create(findMyParcel, "FindMyParcel", "Giriş yapmış müşterinin kargosunu bulur.")]);
    }

    private static string FindMyParcel() => Parcels.FindFor(RunInfo.Current?.Customer);
}

internal sealed class RememberCustomerMiddleware
{
    // Yanlış: agent'ın tek bir middleware nesnesi vardır, bu yüzden bütün çalıştırmalar bu alanı paylaşır.
    private string? _customer;

    public string FindMyParcel() => Parcels.FindFor(_customer);

    public async Task InvokeAsync(
        IEnumerable<ChatMessage> messages, AgentSession? session, AgentRunOptions? options,
        Func<IEnumerable<ChatMessage>, AgentSession?, AgentRunOptions?, CancellationToken, Task> next, CancellationToken cancellationToken)
    {
        _customer = RunInfo.From(options)?.Customer;
        await next(messages, session, options, cancellationToken);
    }
}

public record FieldComparison(CustomerAnswers WithField, CustomerAnswers WithRunOptions);

public record CustomerAnswers(string AnswerToFirst, string AnswerToSecond);
