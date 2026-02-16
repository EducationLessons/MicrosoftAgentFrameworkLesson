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

// 4. Executing the request via the Agent Framework
var response = await agent.RunAsync(
    "Prepare a healthy breakfast with coffee and clean up the kitchen afterwards.");


Console.WriteLine("--- Daily Task Breakdown ---");
Console.WriteLine(response.Text);
