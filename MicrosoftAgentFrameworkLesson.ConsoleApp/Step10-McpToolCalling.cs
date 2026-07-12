using Microsoft.Extensions.AI;
using ModelContextProtocol.Client;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp
{
    // MCP (Model Context Protocol): Dis araclar/servisleri bir istemci-sunucu protokolu
    // uzerinden modele sunmanin standart yoludur. Bir MCP sunucusuna baglanip onun sundugu
    // araclari (tools) cekebilir, bunlari dogrudan ChatOptions.Tools'a verebiliriz;
    // FunctionInvokingChatClient/UseFunctionInvocation bu araclari normal AIFunction'larmis
    // gibi otomatik cagirir.
    // Bu ornekte, token/API anahtari gerektirmeyen ucretsiz ve resmi ornek MCP sunucusu
    // (@modelcontextprotocol/server-everything) kullaniliyor; calistirmak icin Node.js/npx
    // gereklidir.
    // Kaynak: https://learn.microsoft.com/en-us/dotnet/ai/get-started-mcp
    // Kaynak: https://learn.microsoft.com/en-us/dotnet/ai/quickstarts/build-mcp-client
    public static class McpToolCallingDemo
    {
        public static async Task RunAsync()
        {
            #region Kurulum
            var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY")
                         ?? throw new InvalidOperationException("OPEN_AI_KEY ortam degiskenini ayarlayin.");

            IChatClient client = new ChatClientBuilder(
                    new OpenAIClient(apiKey)
                        .GetChatClient("gpt-4o-mini")
                        .AsIChatClient())
                .UseFunctionInvocation()
                .Build();

            Console.WriteLine("====== MCP Arac Cagirma Ornegi ======\n");
            #endregion

            #region MCP Client Olusturma ve Araclari Listeleme
            // MCP sunucusuna stdio (standart giris/cikis) uzerinden baglanilir.
            // npx komutu, herhangi bir token/kimlik dogrulama gerektirmeyen sunucu
            // paketini indirip calistirir.
            await using McpClient mcpClient = await McpClient.CreateAsync(
                new StdioClientTransport(new()
                {
                    Name = "Everything MCP Server",
                    Command = "npx",
                    Arguments = ["-y", "@modelcontextprotocol/server-everything"],
                }));

            // Sunucunun sundugu araclar AITool'a otomatik cevrilerek gelir.
            IList<McpClientTool> tools = await mcpClient.ListToolsAsync();

            Console.WriteLine("Sunucudan alinan araclar:");
            foreach (McpClientTool tool in tools)
            {
                Console.WriteLine($"  - {tool.Name}: {tool.Description}");
            }
            Console.WriteLine();
            #endregion

            #region Araclari Kullanarak Sohbet
            var chatOptions = new ChatOptions
            {
                Tools = [.. tools]
            };

            List<ChatMessage> chatHistory =
            [
                new(ChatRole.User, "'add' aracini kullanarak 7 ile 35'i topla ve sonucu soyle.")
            ];

            ChatResponse response = await client.GetResponseAsync(chatHistory, chatOptions);

            Console.WriteLine($"Model yaniti: {response.Text}");
            #endregion
        }
    }
}
