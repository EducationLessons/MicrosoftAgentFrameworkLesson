// Ayrı bir process'te çalışan hosted agent'ı Responses protokolüyle çağırır. Konuşmayı karşı taraf saklar.

// Kütüphanenin Responses desteği deneyseldir. Bu satır olmadan derleme OPENAI001 hatasıyla durur.
#pragma warning disable OPENAI001

using System.ClientModel;
using System.ClientModel.Primitives;
using Microsoft.Extensions.AI;
using OpenAI;

namespace Part3.Publish.Api.Lessons.L3_11_FoundryHostedAgents;

public static class AskHostedAgent
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/ask-hosted-agent", AskAsync);
    }

    private async static Task<IResult> AskAsync(string question, string? previousResponseId, IConfiguration configuration, CancellationToken cancellationToken)
    {
        string address = configuration["HostedAgent:Url"]
            ?? throw new InvalidOperationException("HostedAgent:Url eksik. Uygulamayı AppHost üzerinden başlatın.");

        var options = new OpenAIClientOptions
        {
            Endpoint = new Uri(address),
            NetworkTimeout = TimeSpan.FromSeconds(30),
            // Tekrar deneme yok: aynı istek iki kez giderse agent aynı koşuyu iki kez kaydedebilir.
            RetryPolicy = new ClientRetryPolicy(maxRetries: 0)
        };

        // Bu bilgisayarda anahtar denetlenmez. Foundry'de bunun yerine bir Microsoft Entra ID token'ı gerekir.
        IChatClient hostedAgent = new OpenAIClient(new ApiKeyCredential("not-checked"), options)
            .GetResponsesClient()
            .AsIChatClient();

        try
        {
            // API hiçbir mesaj saklamaz; yalnızca önceki cevabın ID'sini gönderir.
            ChatResponse response = await hostedAgent.GetResponseAsync(
                question, new ChatOptions { ConversationId = previousResponseId }, cancellationToken);

            return Results.Ok(new HostedAgentReply(response.ResponseId, response.Text));
        }
        catch (ClientResultException exception) when (exception.Status is 400 or 404)
        {
            return Results.Problem("Hosted agent bu konuşmayı tanımıyor.", statusCode: StatusCodes.Status404NotFound);
        }
        catch (Exception exception) when (exception is ClientResultException or HttpRequestException or OperationCanceledException)
        {
            return Results.Problem("Hosted agent cevap veremedi.", statusCode: StatusCodes.Status503ServiceUnavailable);
        }
    }
}

public record HostedAgentReply(string? ResponseId, string Answer);
