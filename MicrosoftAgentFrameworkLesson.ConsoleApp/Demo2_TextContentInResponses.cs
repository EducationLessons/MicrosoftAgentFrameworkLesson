using System.Text;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp;

/// <summary>
/// DEMO 2 — TextContent: The Most Common Content Type
///
/// TextContent carries textual data. It appears in both input
/// (user prompts) and output (agent responses).
/// The .Text property on responses aggregates all TextContent.
/// </summary>
public static class Demo2_TextContentInResponses
{
    public static async Task RunAsync(ChatClientAgent agent)
    {
        Console.WriteLine("╔═══════════════════════════════════════════════╗");
        Console.WriteLine("║  DEMO 2 — TextContent in Agent Responses       ║");
        Console.WriteLine("╚═══════════════════════════════════════════════╝\n");

        const string prompt = "What is the weather like in Amsterdam?";
        AgentResponse response = await agent.RunAsync(prompt);

        // 2a. The shortcut: response.Text aggregates ALL TextContent
        Console.WriteLine("── 2a. response.Text (aggregated TextContent) ──");
        Console.WriteLine(response.Text);

        // 2b. What response.Text does internally: iterate messages → TextContent
        Console.WriteLine("\n── 2b. Manual TextContent extraction ──");
        var manualText = new StringBuilder();
        foreach (var msg in response.Messages)
        {
            Console.WriteLine($"\n  ChatMessage → Role: {msg.Role}, Contents: {msg.Contents.Count}");

            foreach (var content in msg.Contents)
            {
                if (content is TextContent tc)
                {
                    manualText.Append(tc.Text);
                    Console.WriteLine($"    ├─ TextContent: \"{AgentSetup.Truncate(tc.Text, 100)}\"");
                }
                else
                {
                    Console.WriteLine($"    ├─ {content.GetType().Name} (not text — skipped by .Text)");
                }
            }
        }
        Console.WriteLine($"\n  Manual == response.Text? {manualText.ToString() == response.Text}");
    }
}
