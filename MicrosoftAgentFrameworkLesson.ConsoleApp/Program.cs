using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

// 1. Securely retrieving the key from the OS
var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY");

if (string.IsNullOrWhiteSpace(apiKey))
{
    Console.WriteLine("Please set the OPEN_AI_KEY environment variable.");
    return;
}

// 2. Creating an IChatClient via Microsoft.Extensions.AI.OpenA