// Builder'ın kontrolleri: beş hatalı graph kurar ve WorkflowBuilder'ın hangilerini yakaladığını gösterir.

using Microsoft.Agents.AI.Workflows;

namespace Part2.AgentFramework.Api.Lessons.L2_29_BuilderAndExecution;

public static class BuilderChecks
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/builder-checks", CheckMistakes);
    }

    private static BuilderCheck[] CheckMistakes()
    {
        Func<Order, Refund> check = Shop.CheckRefund;
        Func<Refund, string> write = refund => $"İade tutarı: {refund.Amount} EUR";

        ExecutorBinding checkRefund = check.BindAsExecutor("CheckRefund");
        ExecutorBinding writeEmail = write.BindAsExecutor("WriteEmail");
        ExecutorBinding sameId = write.BindAsExecutor("CheckRefund");

        return
        [
            // Bir string, "bu kimliğe sahip executor sonra eklenecek" demektir. Burada hiç eklenmiyor.
            Try("Eksik executor", () => new WorkflowBuilder(checkRefund).AddEdge(checkRefund, "WriteEmail").Build()),

            Try("Başlangıçtan yol yok", () => new WorkflowBuilder(checkRefund).WithOutputFrom(writeEmail).Build()),

            Try("Aynı kimlik iki kez", () => new WorkflowBuilder(checkRefund).AddEdge(checkRefund, sameId).Build()),

            // WriteEmail bir string gönderir, CheckRefund ise bir Order bekler.
            Try("Türler uyuşmuyor", () => new WorkflowBuilder(writeEmail).AddEdge(writeEmail, checkRefund).Build()),

            Try("Aynı edge iki kez", () => new WorkflowBuilder(checkRefund)
                .AddEdge(checkRefund, writeEmail)
                .AddEdge(checkRefund, writeEmail)
                .Build())
        ];
    }

    private static BuilderCheck Try(string mistake, Func<Workflow> build)
    {
        try
        {
            build();
            return new BuilderCheck(mistake, Found: false, "Hata yok, workflow oluştu.");
        }
        catch (InvalidOperationException exception)
        {
            return new BuilderCheck(mistake, Found: true, exception.Message);
        }
    }
}

public record BuilderCheck(string Mistake, bool Found, string Message);
