var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.MicrosoftAgentFrameworkLesson_ConsoleApp>("microsoftagentframeworklesson-consoleapp");

builder.Build().Run();
