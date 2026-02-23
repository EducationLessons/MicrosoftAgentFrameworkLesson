
var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY")
            ?? throw new InvalidOperationException(
                "Set the OPEN_AI_KEY environment variable before running this demo.");

// Lesson 2 - Context Providers

// Demo 1: Built-in registration pattern - inject current date via a custom provider.
await MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson2.Demo1_BuiltInPattern.RunAsync(apiKey);

// Demo 2: Simple custom provider with session state - store and recall notes.
// await MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson2.Demo2_SimpleProvider.RunAsync(apiKey);
