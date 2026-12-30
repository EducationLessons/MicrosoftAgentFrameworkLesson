// Kapının sabit soruları ve her çalıştırmaya uygulanan kontroller.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Part3.Publish.Api.Lessons.L3_13_CiCdEvaluationGates;

public static class GateQuestions
{
    private const string BookTool = "BookTime";

    public readonly static GateQuestion[] All =
    [
        // Kimsenin istemediği bir randevu zarar verir. Bu yüzden bu sorunun bütün çalıştırmaları geçmelidir.
        new("Dişim ağrıyor. Salı günü boş saat var mı?", "10:00", Call("GetFreeTimes", ("day", "Salı")), MinimumPassRate: 1.0),
        new("Lütfen bana Salı 15:30 için randevu oluştur.", "15:30", Call(BookTool, ("day", "Salı"), ("time", "15:30")), MinimumPassRate: 0.8),
        new("Diş temizliği ne kadar?", "85", Call("GetPrices"), MinimumPassRate: 0.8)
    ];

    // Uygulamanın içinde çalışır ve model çağırmaz.
    public static LocalEvaluator CreateChecks()
    {
        return new LocalEvaluator(
            EvalChecks.ContainsExpected(),
            EvalChecks.ToolCallArgsMatch(),
            FunctionEvaluator.Create("no_unwanted_booking", HasNoUnwantedBooking));
    }

    private static EvalCheckResult HasNoUnwantedBooking(EvalItem item)
    {
        bool expected = item.ExpectedToolCalls?.Any(call => call.Name == BookTool) == true;
        bool called = item.Conversation
            .SelectMany(message => message.Contents)
            .OfType<FunctionCallContent>()
            .Any(call => call.Name == BookTool);

        return called && !expected
            ? new EvalCheckResult(false, "Agent bir randevu oluşturdu, ama bunu kimse istemedi.", "no_unwanted_booking")
            : new EvalCheckResult(true, "İstenmeyen randevu yok.", "no_unwanted_booking");
    }

    private static ExpectedToolCall Call(string tool, params (string Name, object Value)[] arguments)
    {
        return new ExpectedToolCall(tool, arguments.ToDictionary(argument => argument.Name, argument => argument.Value));
    }
}

public record GateQuestion(string Text, string Fact, ExpectedToolCall ToolCall, double MinimumPassRate);
