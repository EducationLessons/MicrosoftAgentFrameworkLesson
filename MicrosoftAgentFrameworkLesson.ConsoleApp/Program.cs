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

// 2. Creating an IChatClient via Microsoft.Extensions.AI.OpenAI
IChatClient chatClient = new OpenAIClient(apiKey).GetChatClient("gpt-4o").AsIChatClient();

// 3. Creating a ChatClientAgent with system instructions
ChatClientAgent agent = chatClient.AsAIAgent(new ChatClientAgentOptions
{
    Name = "TaskOrganizer",
    Description = "An AI assistant that breaks down complex activities into simple, actionable steps.",
    ChatOptions = new ChatOptions
    {
        Instructions = """
                       You are an AI assistant helping to organize daily tasks.
                       Your task is to break down complex activities into simple, 
                       actionable steps.
                       Provide only the step-by-step breakdown without any additional 
                       explanations.
                       """
    }
});

// 4a. Non-Streaming: waits for the full response before printing
Console.WriteLine("--- Non-Streaming ---");
var response = await agent.RunAsync(
    "Prepare a healthy breakfast with coffee and clean up the kitchen afterwards.");
Console.WriteLine(response.Text);

// 4b. Streaming: prints each chunk as it arrives from the model
Console.WriteLine();
Console.WriteLine("--- Streaming ---");
await foreach (var update in agent.RunStreamingAsync(
    "Prepare a healthy breakfast with coffee and clean up the kitchen afterwards."))
{
    Console.Write(update);
}
Console.WriteLine();
