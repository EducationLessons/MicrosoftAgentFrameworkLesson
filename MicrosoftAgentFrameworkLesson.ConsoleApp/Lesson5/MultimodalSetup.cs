using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson5;

/// <summary>
/// Helper class for setting up multimodal (vision) agents
/// </summary>
public static class MultimodalSetup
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

    /// <summary>
    /// Creates a vision-capable agent that can analyze images
    /// </summary>
    public static ChatClientAgent CreateVisionAgent(
        IChatClient chatClient,
        string agentName = "VisionAgent",
        string instructions = "You are a helpful agent that can analyze images and provide detailed descriptions.")
    {
        return chatClient.AsAIAgent(new ChatClientAgentOptions
        {
            Name = agentName,
            Description = instructions
        });
    }
}
