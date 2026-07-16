using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson4;

/// <summary>
/// Extracts structured CV information from a PDF document.
/// </summary>
internal static class Demo6_CvExtraction
{
    private const string CvFileName = "fatih_cakiroglu_cv.pdf";

    /// <summary>
    /// Sends the CV PDF to the agent and prints its structured content.
    /// </summary>
    public static async Task RunAsync(IChatClient chatClient)
    {
        ArgumentNullException.ThrowIfNull(chatClient);

        Console.WriteLine("╔═══════════════════════════════════════════════╗");
        Console.WriteLine("║  DEMO 6 — CV Information Extraction           ║");
        Console.WriteLine("╚═══════════════════════════════════════════════╝\n");

        var cvPath = Path.Combine(AppContext.BaseDirectory, CvFileName);
        if (!File.Exists(cvPath))
        {
            throw new FileNotFoundException($"CV file was not found at '{cvPath}'.", cvPath);
        }

        var agent = StructuredOutputSetup.CreateStructuredAgent<CvInfo>(
            chatClient,
            agentName: "CvExtractor",
            instructions: "Extract only information explicitly present in the supplied CV. " +
                          "Return the candidate's name, email, phone number, skills, work experience, and education. " +
                          "Do not infer or invent missing information.",
            schemaDescription: "CV information containing name, email, phone, skills, experience, and education");

        var pdfContent = await DataContent.LoadFromAsync(cvPath, "application/pdf");
        pdfContent.Name = CvFileName;


        var message = new ChatMessage(ChatRole.User,
        [
            new TextContent("Read the attached CV and extract its information into the required structure."),
            pdfContent
        ]);

        Console.WriteLine($"Sending {CvFileName} to the LLM...\n");

        var response = await agent.RunAsync<CvInfo>(
            message,
            session: null,
            serializerOptions: JsonSerializerOptions.Web,
            options: null);

        Console.WriteLine("Extracted CV Information:");
        StructuredOutputSetup.PrintJson(response.Result);
        Console.WriteLine("\n✓ Demo 6 completed successfully!");
    }
}

internal sealed record CvInfo
{
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonPropertyName("email")]
    public string? Email { get; init; }

    [JsonPropertyName("phone")]
    public string? Phone { get; init; }

    [JsonPropertyName("skills")]
    public List<string>? Skills { get; init; }

    [JsonPropertyName("experience")]
    public List<string>? Experience { get; init; }

    [JsonPropertyName("education")]
    public List<string>? Education { get; init; }
}
