using System;
using MicrosoftAgentFrameworkLesson.ConsoleApp.Agents;

Console.WriteLine("Starting Agent Skills Demonstrations...\n");

await CarRentalFileSkillDemo.RunAsync();
Console.WriteLine("\n-----------------------------------------------\n");

await CarRentalInlineSkillDemo.RunAsync();
Console.WriteLine("\n-----------------------------------------------\n");

await CarRentalClassSkillDemo.RunAsync();
Console.WriteLine("\n-----------------------------------------------\n");

Console.WriteLine("Demos completed. Press Enter to exit...");
Console.ReadLine();