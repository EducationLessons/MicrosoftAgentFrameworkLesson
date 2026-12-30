// Ders 3.5 (Bir agent'ı A2A ile yayınlama): iki agent'ı kaydeder, A2A adreslerini /3-05 altında açar.

namespace Part3.Publish.Api.Lessons.L3_05_PublishingOverA2A;

public static class Lesson
{
    public static void AddLesson305(this WebApplicationBuilder builder)
    {
        PublishAgent.Register(builder);
        KeepConversation.Register(builder);
    }

    public static void MapLesson305(this WebApplication app)
    {
        // Diğer uygulamaların ulaşabileceği adres. Agent card'lara yazılır.
        string publicUrl = app.Configuration["PublicUrl"]
            ?? throw new InvalidOperationException("PublicUrl eksik. Uygulamayı AppHost üzerinden başlatın.");

        PublishAgent.Map(app);
        DescribeAgent.Map(app, publicUrl);
        AddJsonRpc.Map(app);
        KeepConversation.Map(app);
        AnnounceSignIn.Map(app, publicUrl);
        CallWithClient.Map(app, publicUrl);
    }
}
