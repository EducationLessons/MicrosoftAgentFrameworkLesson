// Ders 1.2 (Token'lar, context window ve temperature): dersin endpoint'lerini /1-02 altında toplar.

using Part1.ExtensionsAI.Api.Lessons.L1_02_TokensContextTemperature.ContextWindow;
using Part1.ExtensionsAI.Api.Lessons.L1_02_TokensContextTemperature.Temperature;
using Part1.ExtensionsAI.Api.Lessons.L1_02_TokensContextTemperature.Tokens;

namespace Part1.ExtensionsAI.Api.Lessons.L1_02_TokensContextTemperature;

public static class Lesson
{
    public static void MapLesson102(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/1-02");

        CountTokensBeforeTheCall.Map(lesson);
        UsageAndCost.Map(lesson);
        SendTheHistory.Map(lesson);
        FillTheWindow.Map(lesson);
        OutputLimit.Map(lesson);
        RepeatWithTemperature.Map(lesson);
    }
}
