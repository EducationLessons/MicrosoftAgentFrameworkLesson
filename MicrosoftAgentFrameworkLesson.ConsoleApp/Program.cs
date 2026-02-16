using MicrosoftAgentFrameworkLesson.ConsoleApp;

// ╔═══════════════════════════════════════════════════════════════════╗
// ║  Microsoft Agent Framework - Interactive Lessons                 ║
// ║                                                                   ║
// ║  Learn the Microsoft Agent Framework through hands-on examples.   ║
// ╚═══════════════════════════════════════════════════════════════════╝

Console.WriteLine("╔═══════════════════════════════════════════════════════╗");
Console.WriteLine("║   Microsoft Agent Framework - Interactive Lessons    ║");
Console.WriteLine("╚═══════════════════════════════════════════════════════╝");

while (true)
{
    Console.WriteLine("\n═══════════════════════════════════════════════════");
    Console.WriteLine("  Select a Lesson:");
    Console.WriteLine("═══════════════════════════════════════════════════");
    Console.WriteLine("  3. Lesson 3 — Message Types");
    Console.WriteLine("  4. Lesson 4 — Structured Output");
    Console.WriteLine("  Q. Quit");
    Console.WriteLine("═══════════════════════════════════════════════════");
    Console.Write("  Choice: ");

    var choice = Console.ReadLine()?.Trim().ToUpperInvariant();
    Console.WriteLine();

    switch (choice)
    {
        case "3":
            await Lesson3Program.RunAsync();
            break;
        case "4":
            await Lesson4Program.RunAsync();
            break;
        case "Q":
            Console.WriteLine("Goodbye!");
            return;
        default:
            Console.WriteLine("  Invalid choice. Please try again.");
            break;
    }
}
