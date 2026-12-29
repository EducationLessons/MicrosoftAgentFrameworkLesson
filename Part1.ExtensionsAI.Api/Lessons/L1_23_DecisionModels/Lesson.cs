// Ders 1.23 (Karar modelleri): karar istemcisini ve TicketRouter'ı kaydeder, endpoint'leri /1-23 altında toplar.

using System.Net.Http.Headers;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_23_DecisionModels;

public static class Lesson
{
    private const string Model = "openai/gpt-6-luna-decisions";

    public static void AddLesson123(this WebApplicationBuilder builder)
    {
        string? apiKey = builder.Configuration["OpenRouter:ApiKey"];
        string endpoint = builder.Configuration["OpenRouter:Endpoint"]
            ?? throw new InvalidOperationException("OpenRouter:Endpoint eksik.");

        builder.Services
            .AddHttpClient<IDecisionClient, OpenRouterDecisionClient>(httpClient => new OpenRouterDecisionClient(httpClient, Model))
            .ConfigureHttpClient(httpClient =>
            {
                httpClient.BaseAddress = new Uri($"{endpoint}/");
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
            });

        builder.Services.AddTransient<TicketRouter>();
    }

    public static void MapLesson123(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/1-23");

        AskYesOrNo.Map(lesson);
        SeveralQuestions.Map(lesson);
        RouteTicket.Map(lesson);
    }
}
