// İsteğe hangi container'ın cevap verdiğini gösterir.

namespace Part3.Publish.Api.Lessons.L3_10_ContainersWithAspire;

public static class WhoAnswered
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/who-answered", Read);
    }

    private static InstanceReport Read(IHostEnvironment environment)
    {
        // Compose dosyası her container'a kendi adını verir. DOTNET_RUNNING_IN_CONTAINER değişkenini .NET imajları tanımlar.
        return new InstanceReport(
            Environment.MachineName,
            Environment.GetEnvironmentVariable("DOTNET_RUNNING_IN_CONTAINER") == "true",
            Environment.UserName,
            environment.EnvironmentName);
    }
}

public record InstanceReport(string AnsweredBy, bool InContainer, string User, string Environment);
