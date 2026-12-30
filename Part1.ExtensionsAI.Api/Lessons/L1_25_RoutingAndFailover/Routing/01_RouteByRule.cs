// RoutingChatClient ile her isteği, bizim yazdığımız bir kurala göre iki modelden birine yönlendirir.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_25_RoutingAndFailover.Routing;

public static class RouteByRule
{
    private const string ClientKey = "1-25-route-by-rule";
    private const int LongQuestionLength = 120;

    public static void AddClient(IServiceCollection services)
    {
        services.AddKeyedChatClient(ClientKey, provider =>
        {
            IChatClient small = provider.GetRequiredKeyedService<IChatClient>(ModelClients.Small);
            IChatClient large = provider.GetRequiredKeyedService<IChatClient>(ModelClients.Large);

            // Kural bizim kodumuzdur: uzun soru güçlü modele, kısa soru ucuz modele gider.
            return RoutingChatClient.Create((context, _) =>
            {
                string question = context.Messages.Last().Text;

                return ValueTask.FromResult(question.Length > LongQuestionLength ? large : small);
            });
        });
    }

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/route-by-rule", AskAsync);
    }

    private async static Task<IResult> AskAsync(string? question, [FromKeyedServices(ClientKey)] IChatClient router, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return Results.Problem("'question' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        // Endpoint tek bir IChatClient görür. Hangi modelin cevap vereceğine router karar verir.
        ChatResponse response = await router.GetResponseAsync(question, cancellationToken: cancellationToken);

        return Results.Ok(new RouteByRuleResponse(response.ModelId, question.Length, response.Text));
    }
}

public record RouteByRuleResponse(string? Model, int QuestionLength, string Answer);
