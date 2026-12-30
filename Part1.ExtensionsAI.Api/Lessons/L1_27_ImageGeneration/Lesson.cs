// Ders 1.27 (Görsel üretme): IImageGenerator'ı kaydeder ve dersin endpoint'lerini /1-27 altında toplar.

using Microsoft.Extensions.AI;
using OpenAI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_27_ImageGeneration;

public static class Lesson
{
    private const string Model = "black-forest-labs/flux.2-klein-4b";

    public static void AddLesson127(this WebApplicationBuilder builder)
    {
        // Shared klasöründeki OpenAIClient zaten OpenRouter'a bakar. Ondan bir görsel modeli için istemci alırız.
        builder.Services
            .AddImageGenerator(provider => provider.GetRequiredService<OpenAIClient>().GetImageClient(Model).AsIImageGenerator())
            .UseOpenTelemetry(sourceName: builder.Environment.ApplicationName);
    }

    public static void MapLesson127(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/1-27");

        GenerateAnImage.Map(lesson);
        SizeAndFormat.Map(lesson);
        ImageAsUrl.Map(lesson);
    }
}
