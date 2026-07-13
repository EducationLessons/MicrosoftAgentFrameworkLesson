using Microsoft.Extensions.AI;
using OpenAI;
using OpenAI.Responses;

#pragma warning disable OPENAI001 // Responses API henuz deneysel (evaluation) asamasindadir.

namespace MicrosoftAgentFrameworkLesson.ConsoleApp
{
    // Step16: HostedMcpServerTool
    // Step10'daki McpClient/StdioClientTransport yaklasiminin aksine, burada
    // uzak MCP sunucusuna biz baglanmiyoruz; sunucu adresini modele bildiriyoruz
    // ve provider (OpenAI), o MCP sunucusunu kendi altyapisi uzerinden dogrudan
    // cagiriyor. Boylece bizim bir MCP istemcisi calistirmamiza gerek kalmiyor.
    public static class Step16_HostedMcpServerToolDemo
    {
        public static async Task RunAsync()
        {
            var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY")
                         ?? throw new InvalidOperationException("OPEN_AI_KEY ortam degiskenini ayarlayin.");

            IChatClient client = new OpenAIClient(apiKey)
                .GetResponsesClient()
                .AsIChatClient("gpt-4o-mini");

            Console.WriteLine("====== Step16: HostedMcpServerTool ======\n");

            // DeepWiki, token gerektirmeyen genel amacli, ucretsiz bir ornek MCP
            // sunucusudur. Kendi MCP sunucunuzun adresini de verebilirsiniz.
            var mcpTool = new HostedMcpServerTool("deepwiki", new Uri("https://mcp.deepwiki.com/mcp"))
            {
                ApprovalMode = HostedMcpServerToolApprovalMode.NeverRequire
            };

            var chatOptions = new ChatOptions
            {
                Tools = [mcpTool]
            };

            List<ChatMessage> chatHistory =
            [
                new(ChatRole.User, "modelcontextprotocol/csharp-sdk deposu ne ise yariyor, kisaca anlat.")
            ];

            ChatResponse response = await client.GetResponseAsync(chatHistory, chatOptions);

            Console.WriteLine($"Model yaniti: {response.Text}");

            // MCP tool'un gercekten cagrilip cagrilmadigini anlamak icin yanit
            // icerikleri arasinda McpServerToolCallContent/McpServerToolResultContent
            // olup olmadigina bakiyoruz (FunctionCallContent/FunctionResultContent
            // client-side AIFunction'lar icindir; hosted MCP tool icin kullanilmaz).
            // Sadece response.Text bos degil diye tool kullanildigi anlamina gelmez;
            // model tool kullanmadan da yanit uretebilir.
            var allContents = response.Messages.SelectMany(m => m.Contents).ToList();

            foreach (var call in allContents.OfType<McpServerToolCallContent>())
            {
                Console.WriteLine($"[MCP Cagrisi] Sunucu: {call.ServerName}, Tool: {call.Name}");
            }

            foreach (var result in allContents.OfType<McpServerToolResultContent>())
            {
                Console.WriteLine($"[MCP Sonucu] CallId: {result.CallId}");
            }

            bool toolWasUsed = allContents.Any(c => c is McpServerToolCallContent or McpServerToolResultContent);
            Console.WriteLine(toolWasUsed
                ? "\n=> MCP tool bu istekte kullanildi."
                : "\n=> MCP tool bu istekte kullanilmadi (model dogrudan yanit verdi).");
        }
    }
}
