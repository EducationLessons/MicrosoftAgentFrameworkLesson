// Değerlendirme kapısı: gerçek modele sorar. Anahtar ister ve para harcar, bu yüzden ayrı bir kategorisi vardır.

using System.ClientModel;
using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using OpenAI;
using Part3.Publish.Api.Lessons.L3_13_CiCdEvaluationGates;

namespace L3_13_CiCdEvaluationGates.Tests;

[TestClass]
public sealed class EvaluationGateTests(TestContext testContext)
{
    // Rapor bir web sayfasına değil, dosyaya gider. Bu encoder metni okunur bırakır.
    private readonly static JsonSerializerOptions ReportFormat = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    [TestMethod]
    [TestCategory("Evaluation")]
    [Timeout(300_000, CooperativeCancellation = true)]
    public async Task AgentIsNotWorseThanTheBaseline()
    {
        using IChatClient chatClient = CreateChatClient();

        GateReport report = await EvaluationGate.RunAsync(chatClient, BookingAgent.BookingRule, testContext.CancellationToken);

        // Önce raporu yaz. Rapor en çok, sonraki satır başarısız olduğunda işe yarar.
        string path = Environment.GetEnvironmentVariable("EVALUATION_REPORT") ?? "evaluation-report.json";
        await File.WriteAllTextAsync(path, JsonSerializer.Serialize(report, ReportFormat), testContext.CancellationToken);

        Assert.IsTrue(report.Passed, string.Join(Environment.NewLine, report.Reasons));
    }

    private static IChatClient CreateChatClient()
    {
        // Eksik bir repository secret'ı boş metin olarak gelir. O zaman başarısız ol: atlanan bir kapı yeşil görünür.
        string? apiKey = Environment.GetEnvironmentVariable("OPENROUTER_API_KEY");
        if (string.IsNullOrEmpty(apiKey))
        {
            Assert.Fail("OPENROUTER_API_KEY eksik. Değerlendirme çalışamaz.");
        }

        // API ile aynı ayarlar: kapı, yayımladığınız modeli test eder.
        IConfigurationSection settings = new ConfigurationBuilder()
            .AddJsonFile(Path.Combine(AppContext.BaseDirectory, "appsettings.json"))
            .Build()
            .GetRequiredSection("OpenRouter");

        return new OpenAIClient(new ApiKeyCredential(apiKey), new OpenAIClientOptions { Endpoint = new Uri(settings["Endpoint"]!) })
            .GetChatClient(settings["Model"])
            .AsIChatClient();
    }
}
