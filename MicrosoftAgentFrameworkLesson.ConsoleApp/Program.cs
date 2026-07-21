
var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY")
             ?? throw new InvalidOperationException(
                 "Set the OPEN_AI_KEY environment variable before running this demo.");

// Lesson 9 — Hosted MCP Tools
// Demo 1: Query the publicly hosted Microsoft Learn MCP server for documentation search.
//await MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson9.Demo1_MicrosoftLearnMCP.RunAsync(apiKey);

// Demo 2: Multi-turn research session using the GitHub hosted MCP server.
//         Requires a GITHUB_PAT environment variable (https://github.com/settings/tokens).
//await MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson9.Demo2_GitHubMCP.RunAsync(apiKey);

// Lesson 10 — Hosted Tools
// Demo 1: Agent with the hosted Web Search tool.
await MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson10.Demo1_WebSearch.RunAsync(apiKey);

// Demo 2: Agent with the hosted Code Interpreter tool.
await MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson10.Demo2_CodeInterpreter.RunAsync(apiKey);
