using MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson9;

// ╔═══════════════════════════════════════════════════════════════════╗
// ║  Lesson 9 — Human-in-the-Loop Tool Approvals                      ║
// ║                                                                   ║
// ║  Demonstrates how to require explicit human approval before an    ║
// ║  agent executes a function tool (human-in-the-loop pattern).      ║
// ║                                                                   ║
// ║  Demo 1: Single tool — full approve / reject flow                 ║
// ║  Demo 2: Mixed tools — safe tool runs freely, destructive tool    ║
// ║          requires approval; multi-turn approval loop helper       ║
// ╚═══════════════════════════════════════════════════════════════════╝

await Demo1_ToolApproval.RunAsync();

Console.WriteLine("\n" + new string('─', 52) + "\n");

await Demo2_MixedApproval.RunAsync();
