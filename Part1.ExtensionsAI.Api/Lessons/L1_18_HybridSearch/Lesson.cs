namespace Part1.ExtensionsAI.Api.Lessons.L1_18_HybridSearch;

public static class Lesson
{
    public static void AddLesson118(this WebApplicationBuilder builder)
    {
        // No health check: the other lessons must also run without this database.
        builder.AddSqlServerDbContext<SupportContext>("support", settings => settings.DisableHealthChecks = true);
    }

    public static void MapLesson118(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/1-18");

        SaveArticles.Map(lesson);
        FullTextSearch.Map(lesson);
        VectorSearch.Map(lesson);
        HybridSearch.Map(lesson);
    }
}
