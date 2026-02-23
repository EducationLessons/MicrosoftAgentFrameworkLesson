
var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY")
            ?? throw new InvalidOperationException(
                "Set the OPEN_AI_KEY environment variable before running this demo.");

// Lesson 2 - Context Providers

// Demo 1: Built-in registration pattern - inject current date via a custom provider.
// await MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson2.Demo1_BuiltInPattern.RunAsync(apiKey);

// Demo 2: Simple custom provider with session state - store and recall notes.
// await MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson2.Demo2_SimpleProvider.RunAsync(apiKey);

// Lesson 3 - Defining Middleware

// Demo 1: Agent run, function calling, and IChatClient middleware end-to-end.
// await MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson3.Demo1_DefiningMiddleware.RunAsync(apiKey);

// Lesson 4 - Chat-Level Middleware

// Demo 1: IChatClient middleware for logging raw LLM requests and responses.
// await MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson4.Demo1_ChatMiddleware.RunAsync(apiKey);

// Lesson 5 - Agent vs Run Scope

// Demo 1: Agent-level (always-on) vs run-level (per-call) middleware scopes.
// await MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson5.Demo1_AgentVsRunScope.RunAsync(apiKey);

// Lesson 6 - Termination and Guardrails

// Demo 1: Guardrail middleware - block sensitive input and truncate long output.
// await MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson6.Demo1_Termination.RunAsync(apiKey);

// Lesson 7 - Result Overrides

// Demo 1: Result override middleware - append a disclaimer to every agent response.
// await MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson7.Demo1_ResultOverrides.RunAsync(apiKey);

// Lesson 8 - Exception Handling

// Demo 1: Exception handling middleware - graceful fallback on timeout and general errors.
// await MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson8.Demo1_ExceptionHandling.RunAsync(apiKey);

// Lesson 9 - Shared State

// Demo 1: Shared state between middleware components via closure-captured dictionary.

Console.WriteLine("=== Microsoft Agent Framework Middleware Demos ===");
await MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson9.Demo1_SharedState.RunAsync(apiKey);
