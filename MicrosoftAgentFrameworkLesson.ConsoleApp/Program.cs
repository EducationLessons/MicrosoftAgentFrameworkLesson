
Console.Write("Starting Lesson 9 demo: Human-in-the-Loop Tool Approvals...");

var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY")
            ?? throw new InvalidOperationException(
                "Set the OPEN_AI_KEY environment variable before running this demo.");