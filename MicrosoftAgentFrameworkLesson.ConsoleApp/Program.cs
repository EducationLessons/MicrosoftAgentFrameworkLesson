using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

// 1. API anahtarını işletim sisteminden güvenli bir şekilde alma
var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY");

if (string.IsNullOrWhiteSpace(apiKey))
{
    Console.WriteLine("Lütfen OPEN_AI_KEY ortam değişkenini ayarlayın.");
    return;
}

// 2. Microsoft.Extensions.AI.OpenAI üzerinden IChatClient oluşturma
IChatClient chatClient = new OpenAIClient(apiKey).GetChatClient("gpt-4o").AsIChatClient();

// 3. Sistem talimatlarıyla ChatClientAgent oluşturma
ChatClientAgent agent = chatClient.AsAIAgent(new ChatClientAgentOptions
{
    Name = "ProjeKoordinatoru",
    Description = "Karmaşık iş ve projeleri gerçek dünya koşullarına uygun, net ve uygulanabilir adımlara bölen bir yapay zeka asistanı.",
    ChatOptions = new ChatOptions
    {
        Instructions = """
                       Sen deneyimli bir proje koordinatörüsün.
                       Kullanıcının verdiği her işi gerçek dünya koşullarına uygun,
                       net, ölçülebilir ve sıralı adımlara böl.
                       Her adımda sorumlu rolü, tahmini süreyi,
                       ihtiyaç duyulan kaynakları ve olası riskleri belirt.
                       Teknik jargon kullanma; tüm paydaşların anlayabileceği
                       açık ve profesyonel bir dille yaz.
                       """
    }
});

// 4a. Non-Streaming: tam yanıt gelmeden önce bekler
Console.WriteLine("--- Non-Streaming ---");
var response = await agent.RunAsync(
    "Şirketin e-ticaret sitesine yeni bir ödeme entegrasyonu eklenmesi gerekiyor. Proje ekibini organize et, görevleri ve sorumluları belirle, zaman çizelgesi oluştur ve yöneticiye kısa bir özet rapor hazırla.");
Console.WriteLine(response.Text);

// 4b. Streaming: modelden her parça geldikçe ekrana yazar
Console.WriteLine();
Console.WriteLine("--- Streaming ---");
await foreach (var update in agent.RunStreamingAsync(
    "Şirketin e-ticaret sitesine yeni bir ödeme entegrasyonu eklenmesi gerekiyor. Proje ekibini organize et, görevleri ve sorumluları belirle, zaman çizelgesi oluştur ve yöneticiye kısa bir özet rapor hazırla."))
{
    Console.Write(update);
}
Console.WriteLine();
