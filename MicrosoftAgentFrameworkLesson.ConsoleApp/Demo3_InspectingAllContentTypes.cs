using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp;

/// <summary>
/// DEMO 3 — All AIContent Subclasses in a Response
///
/// Agent responses may contain many content types beyond text.
/// This demo inspects every content item using pattern matching.
/// </summary>
public static class Demo3_InspectingAllContentTypes
{
    public static async Task RunAsync(ChatClientAgent agent)
    {
        Console.WriteLine("╔═══════════════════════════════════════════════╗");
        Console.WriteLine("║  DEMO 3 — Inspecting All Content Types          ║");
        Console.WriteLine("╚═══════════════════════════════════════════════╝\n");

        const string prompt = "What is the weather like in Amsterdam?";
        AgentResponse response = await agent.RunAsync(prompt);

        Console.WriteLine($"Messages in response: {response.Messages.Count}\n");

        int textCount = 0, dataCount = 0, uriCount = 0, funcCallCount = 0, funcResultCount = 0, usageCount = 0, otherCount = 0;

        foreach (var message in response.Messages)
        {
            Console.WriteLine($"┌─ ChatMessage [Role: {message.Role}]");
            Console.WriteLine($"│  Content items: {message.Contents.Count}");

            foreach (var content in message.Contents)
            {
                switch (content)
                {
                    case TextContent tc:
                        textCount++;
                        Console.WriteLine($"│  ├─ TextContent");
                        Console.WriteLine($"│  │    Text: \"{AgentSetup.Truncate(tc.Text)}\"");
                        break;

                    case DataContent dc:
                        dataCount++;
                        Console.WriteLine($"│  ├─ DataContent");
                        Console.WriteLine($"│  │    MediaType: {dc.MediaType}");
                        Console.WriteLine($"│  │    HasData: {dc.Data.Length > 0}");
                        break;

                    case UriContent urc:
                        uriCount++;
                        Console.WriteLine($"│  ├─ UriContent");
                        Console.WriteLine($"│  │    Uri: {urc.Uri}");
                        break;

                    case FunctionCallContent fc:
                        funcCallCount++;
                        Console.WriteLine($"│  ├─ FunctionCallContent");
                        Console.WriteLine($"│  │    Name: {fc.Name}");
                        Console.WriteLine($"│  │    CallId: {fc.CallId}");
                        Console.WriteLine($"│  │    Arguments: {fc.Arguments}");
                        break;

                    case FunctionResultContent fr:
                        funcResultCount++;
                        Console.WriteLine($"│  ├─ FunctionResultContent");
                        Console.WriteLine($"│  │    CallId: {fr.CallId}");
                        Console.WriteLine($"│  │    Result: {AgentSetup.Truncate(fr.Result?.ToString())}");
                        break;

                    case UsageContent us:
                        usageCount++;
                        Console.WriteLine($"│  ├─ UsageContent");
                        Console.WriteLine($"│  │    Input: {us.Details.InputTokenCount}, Output: {us.Details.OutputTokenCount}");
                        break;

                    default:
                        otherCount++;
                        Console.WriteLine($"│  ├─ {content.GetType().Name} (unknown/custom)");
                        break;
                }
            }

            Console.WriteLine("└──────────────────────────────────");
        }

        Console.WriteLine("\n── Content Type Summary ──");
        Console.WriteLine($"  TextContent           : {textCount}");
        Console.WriteLine($"  DataContent           : {dataCount}");
        Console.WriteLine($"  UriContent            : {uriCount}");
        Console.WriteLine($"  FunctionCallContent   : {funcCallCount}");
        Console.WriteLine($"  FunctionResultContent : {funcResultCount}");
        Console.WriteLine($"  UsageContent          : {usageCount}");
        Console.WriteLine($"  Other                 : {otherCount}");
    }
}
