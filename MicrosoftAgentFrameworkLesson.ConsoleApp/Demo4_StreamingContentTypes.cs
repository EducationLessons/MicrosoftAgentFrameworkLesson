using System.Text;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp;

/// <summary>
/// DEMO 4 — Message Types in Streaming Responses
///
/// Streaming chunks (AgentResponseUpdate) also have a Contents
/// collection. Each chunk may carry text fragments, tool calls,
/// or other AIContent items.
/// </summary>
public static class Demo4_StreamingContentTypes
{
    public static async Task RunAsync(ChatClientAgent agent)
    {
        Console.WriteLine("╔═══════════════════════════════════════════════╗");
        Console.WriteLine("║  DEMO 4 — Content Types in Streaming            ║");
        Console.WriteLine("╚═══════════════════════════════════════════════╝\n");

        const string prompt = "What is the weather like in Amsterdam?";

        int chunkIndex = 0;
        var contentTypeCounts = new Dictionary<string, int>();
        var streamedText = new StringBuilder();

        await foreach (AgentResponseUpdate update in agent.RunStreamingAsync(prompt))
        {
            if (!string.IsNullOrEmpty(update.Text))
            {
                streamedText.Append(update.Text);
                Console.Write(update.Text);
            }

            foreach (var content in update.Contents)
            {
                var typeName = content.GetType().Name;
                contentTypeCounts[typeName] = contentTypeCounts.GetValueOrDefault(typeName) + 1;

                switch (content)
                {
                    case TextContent:
                        break;
                    case FunctionCallContent fc:
                        Console.Write($"\n  [Chunk #{chunkIndex}] FunctionCallContent → {fc.Name}({fc.Arguments})");
                        break;
                    case FunctionResultContent fr:
                        Console.Write($"\n  [Chunk #{chunkIndex}] FunctionResultContent → {AgentSetup.Truncate(fr.Result?.ToString(), 60)}");
                        break;
                    case DataContent dc:
                        Console.Write($"\n  [Chunk #{chunkIndex}] DataContent → {dc.MediaType}, {dc.Data.Length} bytes");
                        break;
                    case UriContent urc:
                        Console.Write($"\n  [Chunk #{chunkIndex}] UriContent → {urc.Uri}");
                        break;
                    case UsageContent us:
                        Console.Write($"\n  [Chunk #{chunkIndex}] UsageContent → In={us.Details.InputTokenCount}, Out={us.Details.OutputTokenCount}");
                        break;
                    default:
                        Console.Write($"\n  [Chunk #{chunkIndex}] {typeName}");
                        break;
                }
            }

            chunkIndex++;
        }

        Console.WriteLine($"\n\n── Streaming Content Type Summary ──");
        Console.WriteLine($"  Total chunks: {chunkIndex}");
        foreach (var (typeName, count) in contentTypeCounts.OrderByDescending(x => x.Value))
            Console.WriteLine($"  {typeName,-30}: {count}");
        Console.WriteLine($"\n  Assembled text ({streamedText.Length} chars):");
        Console.WriteLine(streamedText);
    }
}
