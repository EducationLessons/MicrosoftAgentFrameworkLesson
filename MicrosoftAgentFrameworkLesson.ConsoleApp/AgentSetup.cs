using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp;

/// <summary>
/// Ortak agent ve chat client kurulumunu sağlayan yardımcı sınıf.
/// </summary>
public static class AgentSetup
{
    public static IChatClient CreateChatClient()
    {
        var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY");
        if (string.IsNullOrWhiteSpace(apiKey))
            throw new InvalidOperationException("Please set the OPEN_AI_KEY environment variable.");

        return new OpenAIClient(apiKey)
            .GetChatClient("gpt-4o")
            .AsIChatClient();
    }

    public static ChatClientAgent CreateWeatherAgent(IChatClient chatClient)
    {
        return chatClient.AsAIAgent(new ChatClientAgentOptions
        {
            Name = "WeatherExpert",
            Description = "An AI assistant that provides weather information and travel tips.",
            ChatOptions = new ChatOptions
            {
                Instructions = """
                               You are a friendly weather and travel assistant.
                               When asked about weather, provide a realistic forecast.
                               When asked about travel tips, give 3-5 concise bullet points.
                               Always keep responses short and informative.
                               """
            }
        });
    }

    public static string? Truncate(string? text, int maxLength = 80)
        => text?.Length > maxLength ? string.Concat(text.AsSpan(0, maxLength), "...") : text;
}
