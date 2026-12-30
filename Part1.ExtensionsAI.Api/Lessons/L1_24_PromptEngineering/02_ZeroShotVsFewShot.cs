// Aynı talimatı önce örneksiz (zero-shot), sonra üç örnekle (few-shot) gönderir.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_24_PromptEngineering;

public static class ZeroShotVsFewShot
{
    private const string Instruction = "Destek mesajı için bir ticket başlığı yaz.";

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/zero-shot-vs-few-shot", WriteTitleAsync);
    }

    private async static Task<ZeroShotVsFewShotResponse> WriteTitleAsync(string message, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // Zero-shot: yalnızca talimat ve mesaj. Model başlığın biçimini kendi seçer.
        ChatMessage[] zeroShot =
        [
            new(ChatRole.System, Instruction),
            new(ChatRole.User, message)
        ];

        // Few-shot: her örnek bir user mesajı ve istenen cevabı taşıyan bir assistant mesajıdır.
        ChatMessage[] fewShot =
        [
            new(ChatRole.System, Instruction),
            new(ChatRole.User, "Merhaba, sabahtan beri B toplantı odasında kimse Wi-Fi'ye bağlanamıyor, üç kişiyiz."),
            new(ChatRole.Assistant, "[Ağ] B toplantı odasında Wi-Fi yok (3 kişi)"),
            new(ChatRole.User, "Excel dün geceki güncellemeden beri açılırken kapanıyor. Yarın rapor teslimim var!"),
            new(ChatRole.Assistant, "[Yazılım] Excel güncellemeden sonra açılmıyor (1 kişi)"),
            new(ChatRole.User, "Muhasebedeki yazıcı kağıt sıkıştırıyor, bütün ekip çıktı alamıyor, sekiz kişiyiz."),
            new(ChatRole.Assistant, "[Donanım] Muhasebe yazıcısı kağıt sıkıştırıyor (8 kişi)"),
            new(ChatRole.User, message)
        ];

        ChatResponse zeroShotResponse = await chatClient.GetResponseAsync(zeroShot, cancellationToken: cancellationToken);
        ChatResponse fewShotResponse = await chatClient.GetResponseAsync(fewShot, cancellationToken: cancellationToken);

        // Örnekler de input token'dır: her çağrıda yeniden gönderilir ve ücretlendirilir.
        return new ZeroShotVsFewShotResponse(
            new TitleResult(zeroShotResponse.Text, zeroShotResponse.Usage?.InputTokenCount),
            new TitleResult(fewShotResponse.Text, fewShotResponse.Usage?.InputTokenCount));
    }
}

public record ZeroShotVsFewShotResponse(TitleResult ZeroShot, TitleResult FewShot);

public record TitleResult(string Title, long? InputTokens);
