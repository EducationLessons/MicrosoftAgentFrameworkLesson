namespace Part2.AgentFramework.Api.Lessons.L2_01_WhatAgentsAre;

public static class Lesson
{
    public static void MapLesson201(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/2-01");

        SameQuestion.Map(lesson);
        NormalCode.Map(lesson);
    }
}
