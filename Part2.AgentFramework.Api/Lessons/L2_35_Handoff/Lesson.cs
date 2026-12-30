// Ders 2.35 (Handoff): dersin endpoint'lerini /2-35 altında toplar.

namespace Part2.AgentFramework.Api.Lessons.L2_35_Handoff;

public static class Lesson
{
    public static void MapLesson235(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/2-35");

        FirstHandoff.Map(lesson);
        ContinueConversation.Map(lesson);
        AllowedHandoffs.Map(lesson);
        WhatEachAgentSees.Map(lesson);
    }
}
