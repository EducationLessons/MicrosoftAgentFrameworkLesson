// See https://aka.ms/new-console-template for more information

using Microsoft.Extensions.AI;
using OpenAI;
using Azure.Identity;
using System.ClientModel.Primitives;

public class Step1
{
    public static async Task RunAsync()
    {
        var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY");


        IChatClient client = new OpenAIClient(apiKey)
            .GetChatClient("gpt-4o-mini")
            .AsIChatClient();


        BearerTokenPolicy tokenPolicy = new(
    new DefaultAzureCredential(),
    "https://ai.azure.com/.default");


const string deploymentName = "gpt-5-mini";
const string endpoint = "https://education-test-resource.services.ai.azure.com/openai/v1";
#pragma warning disable OPENAI001 // Experimental: AuthenticationPolicy-based OpenAIClient constructor
        IChatClient client2 = new OpenAIClient(
                authenticationPolicy: tokenPolicy,
                options: new OpenAIClientOptions { Endpoint = new Uri(endpoint) })
            .GetChatClient(deploymentName)
            .AsIChatClient();
#pragma warning restore OPENAI001

Console.WriteLine("====== IChatClient — GetResponseAsync (Basic Chat) ======\n");

// Demo 1: Single question
Console.WriteLine("--- Demo 1: Single Question ---");
ChatResponse r1 = await client2.GetResponseAsync("Bilgisayarlarda RAM ne anlama gelir?");
Console.WriteLine(r1.Text);
Console.WriteLine();

// Demo 2: System prompt + user message
Console.WriteLine("--- Demo 2: System Prompt ---");
ChatResponse r2 = await client.GetResponseAsync(
[
    new ChatMessage(ChatRole.System, "You are a concise IT support agent. Answer in one sentence."),
    new ChatMessage(ChatRole.User, "Bilgisayarım neden yavaş çalışıyor?")
]);
Console.WriteLine(r2.Text);
Console.WriteLine();

// Demo 3: Multi-turn conversation with history
Console.WriteLine("--- Demo 3: Multi-Turn Conversation ---");
var history = new List<ChatMessage>();
string[] questions =
[
    "İnternetin büyük bir kısmı hangi işletim sistemi üzerinde çalışır?",
    "Bu işletim sisteminin sunucular arasındaki pazar payı nedir?",
    "Bunun için popüler bir web sunucusu yazılımının adını söyle."
];

foreach (var question in questions)
{
    Console.WriteLine($"Q: {question}");
    history.Add(new ChatMessage(ChatRole.User, question));

    ChatResponse response = await client.GetResponseAsync(history);
    Console.WriteLine($"A: {response.Text}");
    history.AddMessages(response);
    Console.WriteLine();
}
    }
}   
