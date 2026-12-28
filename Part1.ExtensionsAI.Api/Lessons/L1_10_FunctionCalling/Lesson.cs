using Microsoft.Extensions.AI;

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
    }

    public static void MapLesson110(this WebApplication app)
    {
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
    }
}
