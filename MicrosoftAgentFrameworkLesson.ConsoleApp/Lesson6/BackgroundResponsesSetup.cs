using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson6;

/// <summary>
/// Helper class for creating agents that support background responses.
///
/// Background responses are supported through AgentRunOptions.AllowBackgroundResponses.
/// The ChatClientAgent (created via AsAIAgent()) implements continuation tokens using
/// ChatClientAgentContinuationToken, which serializes conversation state for polling
/// and stream resumption scenarios.
/// </summary>
public static class BackgroundResponsesSetup
{
    public static AIAgent CreateAgent(string modelName = "gpt-4o")
    {
        var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY");
        if (string.IsNullOrWhiteSpace(apiKey))
            throw new InvalidOperationException("Please set the OPEN_AI_KEY environment variable.");

        return new OpenAIClient(apiKey)
            .GetChatClient(modelName)
            .AsIChatClient()
            .AsAIAgent(new ChatClientAgentOptions
            {
                Name = "BackgroundResponseAgent",
                Description = "An agent that demonstrates background responses and continuation tokens."
            });
    }
}
