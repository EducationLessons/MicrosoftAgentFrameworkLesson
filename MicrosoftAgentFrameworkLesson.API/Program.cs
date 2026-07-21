using System.Runtime.CompilerServices;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using OpenAI;
using OpenAI.Responses;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY");
if (string.IsNullOrWhiteSpace(apiKey))
{
    throw new InvalidOperationException("Lütfen OPEN_AI_KEY ortam değişkenini ayarlayın.");
}

const string ProjeKoordinatoruInstructions = """
                                              Sen deneyimli bir proje koordinatörüsün.
                                              Kullanıcının verdiği her işi gerçek dünya koşullarına uygun,
                                              net, ölçülebilir ve sıralı adımlara böl.
                                              Her adımda sorumlu rolü, tahmini süreyi,
                                              ihtiyaç duyulan kaynakları ve olası riskleri belirt.
                                              Teknik jargon kullanma; tüm paydaşların anlayabileceği
                                              açık ve profesyonel bir dille yaz.
                                              """;

const string ProjeKoordinatoruDescription =
    "Karmaşık iş ve projeleri gerçek dünya koşullarına uygun, net ve uygulanabilir adımlara bölen bir yapay zeka asistanı.";

// Agent backed by the OpenAI Chat Completions API.
builder.Services.AddKeyedSingleton(AgentKeys.Completion, (_, _) =>
{
    IChatClient chatClient = new OpenAIClient(apiKey).GetChatClient("gpt-4o").AsIChatClient();

    return chatClient.AsAIAgent(new ChatClientAgentOptions
    {
        Name = "ProjeKoordinatoru-Completion",
        Description = ProjeKoordinatoruDescription,
        ChatOptions = new ChatOptions
        {
            Instructions = ProjeKoordinatoruInstructions
        }
    });
});

// Agent backed by the OpenAI Responses API.
#pragma warning disable OPENAI001
builder.Services.AddKeyedSingleton(AgentKeys.Response, (_, _) =>
{
    var responsesClient = new OpenAIClient(apiKey).GetResponsesClient();

    return responsesClient.AsAIAgent(
        new ChatClientAgentOptions
        {
            Name = "ProjeKoordinatoru-Response",
            Description = ProjeKoordinatoruDescription,
            ChatOptions = new ChatOptions
            {
                Instructions = ProjeKoordinatoruInstructions
            }
        },
        "gpt-4o");
});
#pragma warning restore OPENAI001

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Endpoints backed by the OpenAI Chat Completions API agent.
var completionAgentEndpoints = app.MapGroup("/api/agent/completion");

completionAgentEndpoints.MapPost("/non-streaming", async (
    AgentRequest request,
    [FromKeyedServices(AgentKeys.Completion)] ChatClientAgent agent,
    CancellationToken cancellationToken) =>
{
    if (string.IsNullOrWhiteSpace(request.Prompt))
    {
        return Results.BadRequest(new { Message = "Prompt boş olamaz." });
    }

    var response = await agent.RunAsync(
        request.Prompt,
        cancellationToken: cancellationToken);

    return Results.Ok(new AgentResponse(response.Text));
})
.WithName("RunCompletionAgentNonStreaming");

completionAgentEndpoints.MapPost("/streaming", IResult (
    AgentRequest request,
    [FromKeyedServices(AgentKeys.Completion)] ChatClientAgent agent,
    CancellationToken cancellationToken) =>
{
    if (string.IsNullOrWhiteSpace(request.Prompt))
    {
        return Results.BadRequest(new { Message = "Prompt boş olamaz." });
    }

    return TypedResults.ServerSentEvents(
        StreamAgentUpdatesAsync(agent, request.Prompt, cancellationToken),
        eventType: "agent-update");
})
.WithName("RunCompletionAgentStreaming");

// Endpoints backed by the OpenAI Responses API agent.
var responseAgentEndpoints = app.MapGroup("/api/agent/response");

responseAgentEndpoints.MapPost("/non-streaming", async (
    AgentRequest request,
    [FromKeyedServices(AgentKeys.Response)] ChatClientAgent agent,
    CancellationToken cancellationToken) =>
{
    if (string.IsNullOrWhiteSpace(request.Prompt))
    {
        return Results.BadRequest(new { Message = "Prompt boş olamaz." });
    }

    var response = await agent.RunAsync(
        request.Prompt,
        cancellationToken: cancellationToken);

    return Results.Ok(new AgentResponse(response.Text));
})
.WithName("RunResponseAgentNonStreaming");

responseAgentEndpoints.MapPost("/streaming", IResult (
    AgentRequest request,
    [FromKeyedServices(AgentKeys.Response)] ChatClientAgent agent,
    CancellationToken cancellationToken) =>
{
    if (string.IsNullOrWhiteSpace(request.Prompt))
    {
        return Results.BadRequest(new { Message = "Prompt boş olamaz." });
    }

    return TypedResults.ServerSentEvents(
        StreamAgentUpdatesAsync(agent, request.Prompt, cancellationToken),
        eventType: "agent-update");
})
.WithName("RunResponseAgentStreaming");

app.Run();

static async IAsyncEnumerable<string> StreamAgentUpdatesAsync(
    ChatClientAgent agent,
    string prompt,
    [EnumeratorCancellation] CancellationToken cancellationToken)
{
    await foreach (var update in agent.RunStreamingAsync(
        prompt,
        cancellationToken: cancellationToken))
    {
        yield return update.ToString();
    }
}

internal sealed record AgentRequest(string Prompt);

internal sealed record AgentResponse(string Text);

/// <summary>
/// Keys used to resolve the keyed <see cref="ChatClientAgent"/> instances registered in DI.
/// </summary>
internal static class AgentKeys
{
    public const string Completion = "completion";
    public const string Response = "response";
}
