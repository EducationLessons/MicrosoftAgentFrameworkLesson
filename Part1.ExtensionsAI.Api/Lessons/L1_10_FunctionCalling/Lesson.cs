// Ders 1.10 (Function calling): tool çalıştıran istemcileri ve veritabanını kaydeder, endpoint'leri /1-10 altında toplar.

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using Part1.ExtensionsAI.Api.Lessons.L1_10_FunctionCalling.Basics;
using Part1.ExtensionsAI.Api.Lessons.L1_10_FunctionCalling.Chat;
using Part1.ExtensionsAI.Api.Lessons.L1_10_FunctionCalling.Database;
using Part1.ExtensionsAI.Api.Lessons.L1_10_FunctionCalling.ToolSelection;

namespace Part1.ExtensionsAI.Api.Lessons.L1_10_FunctionCalling;

public static class Lesson
{
    public static void AddLesson110(this WebApplicationBuilder builder)
    {
        // İki istemci de ortak chat client'ı kullanır ve tool'ları çalıştıran döngüyü ekler.
        builder.Services.AddKeyedChatClient("function-calling", services => services.GetRequiredService<IChatClient>())
            .UseFunctionInvocation();

        builder.Services.AddKeyedChatClient("function-calling-one-round", services => services.GetRequiredService<IChatClient>())
            .UseFunctionInvocation(configure: client => client.MaximumIterationsPerRequest = 1);

        // Veriler bellekte durur ve uygulama kapanınca silinir. Gerçek bir veritabanı için yalnızca bu satır değişir.
        builder.Services.AddDbContext<BookStoreContext>(options => options.UseInMemoryDatabase("book-store"));
        builder.Services.AddScoped<BookStoreTools>();
    }

    public static void MapLesson110(this WebApplication app)
    {
        // Başlangıçta HTTP isteği yoktur, bu yüzden scoped DbContext için bir scope açarız.
        using (IServiceScope scope = app.Services.CreateScope())
        {
            scope.ServiceProvider.GetRequiredService<BookStoreContext>().Database.EnsureCreated();
        }

        RouteGroupBuilder lesson = app.MapGroup("/1-10");

        OneTool.Map(lesson);
        MessagesOfTheCall.Map(lesson);
        CallTheToolYourself.Map(lesson);
        SeveralTools.Map(lesson);
        ToolChoice.Map(lesson);
        LoopLimit.Map(lesson);
        StreamWithTools.Map(lesson);
        ChatWithTools.Map(lesson);
        ReadTheHistory.Map(lesson);
        ToolsWithDbContext.Map(lesson);
    }
}
