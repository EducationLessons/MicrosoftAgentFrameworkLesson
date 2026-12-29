// Ders 1.1 (Üretken yapay zekâ nedir?): dersin endpoint'lerini /1-01 altında toplar.

using Part1.ExtensionsAI.Api.Lessons.L1_01_WhatGenerativeAiIs.RefundDecision;
using Part1.ExtensionsAI.Api.Lessons.L1_01_WhatGenerativeAiIs.Tokens;

namespace Part1.ExtensionsAI.Api.Lessons.L1_01_WhatGenerativeAiIs;

public static class Lesson
{
    public static void MapLesson101(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/1-01");

        RefundByRule.Map(lesson);
        RefundByModel.Map(lesson);
        SplitIntoTokens.Map(lesson);
        PredictNextToken.Map(lesson);
    }
}
