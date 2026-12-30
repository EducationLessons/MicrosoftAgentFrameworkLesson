// Ders 2.24 (Guardrail'ler, sonuç değiştirme ve exception'lar): middleware sınıflarını kaydeder ve dersin endpoint'lerini /2-24 altında toplar.

using Part2.AgentFramework.Api.Lessons.L2_24_GuardrailsOverridesExceptions.Exceptions;
using Part2.AgentFramework.Api.Lessons.L2_24_GuardrailsOverridesExceptions.Guardrails;
using Part2.AgentFramework.Api.Lessons.L2_24_GuardrailsOverridesExceptions.ResultOverrides;

namespace Part2.AgentFramework.Api.Lessons.L2_24_GuardrailsOverridesExceptions;

public static class Lesson
{
    public static void AddLesson224(this WebApplicationBuilder builder)
    {
        builder.Services.AddSingleton<ToolResultMask>();
        builder.Services.AddSingleton<ToolErrorHandler>();
        builder.Services.AddSingleton<SafeAnswer>();
    }

    public static void MapLesson224(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/2-24");

        BlockInput.Map(lesson);
        CheckAnswer.Map(lesson);
        StopToolLoop.Map(lesson);
        AddNotice.Map(lesson);
        MaskStreaming.Map(lesson);
        ChangeToolResult.Map(lesson);
        WhatTheSessionKeeps.Map(lesson);
        ToolErrors.Map(lesson);
        ModelErrors.Map(lesson);
        TimeLimit.Map(lesson);
        MiddlewareErrors.Map(lesson);
    }
}
