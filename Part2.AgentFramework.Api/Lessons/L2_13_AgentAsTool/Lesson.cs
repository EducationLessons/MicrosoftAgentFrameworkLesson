// Ders 2.13 (Bir agent'ı tool olarak kullanmak): dersin endpoint'lerini /2-13 altında toplar.

namespace Part2.AgentFramework.Api.Lessons.L2_13_AgentAsTool;

public static class Lesson
{
    public static void MapLesson213(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/2-13");

        AgentToTool.Map(lesson);
        ChooseSpecialist.Map(lesson);
        WhatTheSpecialistSees.Map(lesson);
        CompareTokens.Map(lesson);
    }
}
