// 02 ve 03 numaralı dosyaların ortak agent'ları: aynı iş ilanına üç farklı soruyla bakarlar.

using System.ComponentModel;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_34_SequentialAndConcurrent;

public static class Reviewers
{
    public const string Fairness = "İlan insanları dışlıyor mu, örneğin yaş, cinsiyet ya da ana dil yüzünden?";
    public const string Facts = "İlanda maaş aralığı, çalışma yeri ve haftalık çalışma saati yazıyor mu?";
    public const string Clarity = "Okuyan kişi görevleri anlıyor mu, yoksa ilan boş kalıp sözlerle mi dolu?";

    public static AIAgent[] Create(IChatClient chatClient, ChatResponseFormat? format = null)
    {
        return
        [
            CreateReviewer(chatClient, "Fairness", Fairness, format),
            CreateReviewer(chatClient, "Facts", Facts, format),
            CreateReviewer(chatClient, "Clarity", Clarity, format)
        ];
    }

    private static AIAgent CreateReviewer(IChatClient chatClient, string name, string question, ChatResponseFormat? format)
    {
        return chatClient
            .AsAIAgent(new ChatClientAgentOptions
            {
                Name = name,
                ChatOptions = new ChatOptions
                {
                    Instructions = $"İş ilanlarını inceliyorsun. Yalnızca şu soruya bak: {question} Tek bir kısa cümleyle cevap ver.",
                    ResponseFormat = format
                }
            })
            .WithTelemetry();
    }
}

public record Review(
    [property: Description("Hiçbir şeyin değişmesi gerekmiyorsa true.")] bool Ok,
    [property: Description("Neyin değişmesi gerektiği, tek bir kısa cümleyle.")] string Comment);
