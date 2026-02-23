
var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY")
            ?? throw new InvalidOperationException(
                "Set the OPEN_AI_KEY environment variable before running this demo.");

// Lesson 1 - Session

// Demo 1: Built-in usage pattern - multi-turn conversation with AgentSession.
await MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson1.Demo1_BasicSession.RunAsync(apiKey);

// Demo 2: Serialization and restoration - persist a session across restarts.
// await MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson1.Demo2_SerializeRestore.RunAsync(apiKey);
