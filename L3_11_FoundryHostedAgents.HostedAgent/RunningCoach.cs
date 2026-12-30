// Agent'ın kendisi. Burada Foundry ile ilgili hiçbir şey yoktur; aynı kod kendi API'nizde de çalışır.

using System.ClientModel;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

namespace L3_11_FoundryHostedAgents.HostedAgent;

internal static class RunningCoach
{
    public static AIAgent Create(IConfiguration configuration)
    {
        // Model Foundry'de değil, OpenRouter'dadır. Anahtar bir ortam değişkeninden gelir, image'ın içinde yoktur.
        string apiKey = Read(configuration, "OpenRouter:ApiKey");
        string model = Read(configuration, "OpenRouter:Model");
        string endpoint = Read(configuration, "OpenRouter:Endpoint");

        IChatClient chatClient = new OpenAIClient(
                new ApiKeyCredential(apiKey),
                new OpenAIClientOptions { Endpoint = new Uri(endpoint) })
            .GetChatClient(model)
            .AsIChatClient();

        return chatClient.AsAIAgent(
            name: "running-coach",
            instructions: "Bir koşu koçusun. En fazla iki kısa cümleyle cevap ver. Kullanıcı bir koşu anlatınca onu save_run ile kaydet.",
            tools: [AIFunctionFactory.Create(RunLog.SaveAsync, "save_run")]);
    }

    private static string Read(IConfiguration configuration, string key)
    {
        // Boş değer de hatadır: Foundry, çözemediği bir secret'ın yerine boş metin koyar.
        string? value = configuration[key];
        return string.IsNullOrWhiteSpace(value) ? throw new InvalidOperationException($"{key} eksik.") : value;
    }
}
