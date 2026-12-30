// Ders 3.6 (AG-UI ile web arayüzü): agent'ları kaydeder, endpoint'leri ve sayfaları /3-06 altında toplar.

using Microsoft.Extensions.FileProviders;

namespace Part3.Publish.Api.Lessons.L3_06_AgUiWebClient;

public static class Lesson
{
    public static void AddLesson306(this WebApplicationBuilder builder)
    {
        RawEvents.Register(builder);
        WebChat.Register(builder);
        BrowserTool.Register(builder);
    }

    public static void MapLesson306(this WebApplication app)
    {
        // Sayfalar wwwroot yerine dersin klasöründedir. Adres: /3-06/page/
        app.UseFileServer(new FileServerOptions
        {
            FileProvider = new PhysicalFileProvider(Path.Combine(app.Environment.ContentRootPath, "Lessons", "L3_06_AgUiWebClient", "Page")),
            RequestPath = "/3-06/page"
        });

        RouteGroupBuilder lesson = app.MapGroup("/3-06");

        RawEvents.Map(lesson);
        WebChat.Map(lesson);
        BrowserTool.Map(lesson);
    }
}
