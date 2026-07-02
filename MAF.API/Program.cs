using Microsoft.Extensions.AI;
using OpenAI;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY");

IChatClient client = new OpenAIClient(apiKey)
    .GetChatClient("gpt-4o-mini")
    .AsIChatClient();
builder.Services.AddChatClient(client);


var app = builder.Build();


app.MapGet("/chat", async (string message, IChatClient chatClient) =>
{
    ChatResponse response = await chatClient.GetResponseAsync(message);
    return response.Text;
});


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}


app.Run();

