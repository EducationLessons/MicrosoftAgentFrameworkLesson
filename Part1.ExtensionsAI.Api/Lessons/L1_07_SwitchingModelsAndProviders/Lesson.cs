// Ders 1.7 (Model ve sağlayıcı değiştirme): dersin endpoint'lerini /1-07 altında toplar.

using Part1.ExtensionsAI.Api.Lessons.L1_07_SwitchingModelsAndProviders.ModelSelection;
using Part1.ExtensionsAI.Api.Lessons.L1_07_SwitchingModelsAndProviders.SeveralModels;

namespace Part1.ExtensionsAI.Api.Lessons.L1_07_SwitchingModelsAndProviders;

public static class Lesson
{
    public static void MapLesson107(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/1-07");

        ModelFromConfiguration.Map(lesson);
        ModelPerRequest.Map(lesson);
        CompareModels.Map(lesson);
        FallbackModel.Map(lesson);
    }
}
