using MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson8;

// ╔═══════════════════════════════════════════════════════════════════╗
// ║  Lesson 8 — Function Tools with Microsoft Agent Framework         ║
// ║                                                                   ║
// ║  This lesson demonstrates how to extend an agent with custom      ║
// ║  C# methods (function tools) so that it can call your code        ║
// ║  automatically during a conversation turn.                        ║
// ║                                                                   ║
// ║  Demo 1: Single function tool   (GetWeather)                      ║
// ║  Demo 2: Multiple function tools (Weather + Currency + DateTime)  ║
// ╚═══════════════════════════════════════════════════════════════════╝

await Demo1_FunctionTools.RunAsync();

Console.WriteLine("\n" + new string('─', 52) + "\n");

await Demo2_MultipleFunctionTools.RunAsync();
