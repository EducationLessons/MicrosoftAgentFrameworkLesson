# .NET AI course

The code of every lesson. Each part of the course is one API project, each lesson is one folder in it, and each subtopic
is one short `.cs` file that you can read from top to bottom.

## Show one lesson

You need the .NET 11 SDK, the [Aspire CLI](https://aspire.dev) 17, and an [OpenRouter](https://openrouter.ai) API key in
the `OPENROUTER_API_KEY` environment variable.

1. Start the AppHost from the root folder with `aspire run`, or run the `AppHost` project in your IDE.
2. Open the lesson's folder and its files `01_...`, `02_...` in order.
3. Send the request with the same number in the lesson's `requests.http`.
4. Open **Traces** in the Aspire dashboard to see the model call. The route starts with the lesson number.

## Lessons

### Part 1: Microsoft.Extensions.AI

Project `Part1.ExtensionsAI.Api`, http://localhost:5101

| Lesson | Folder | Routes | Articles |
|---|---|---|---|
| 1.3 | [L1_03_DotNetAiStack](Part1.ExtensionsAI.Api/Lessons/L1_03_DotNetAiStack) | `/1-03/...` | The .NET AI Stack: Where Extensions.AI and Agent Framework Fit |
| 1.4 | [L1_04_GettingAResponse](Part1.ExtensionsAI.Api/Lessons/L1_04_GettingAResponse) | `/1-04/...` | IChatClient: GetResponseAsync |
| 1.7 | [L1_07_SwitchingModelsAndProviders](Part1.ExtensionsAI.Api/Lessons/L1_07_SwitchingModelsAndProviders) | `/1-07/...` | Switching Models and Providers with IChatClient |

### Part 2: Microsoft Agent Framework

Project `Part2.AgentFramework.Api`, http://localhost:5201. No lessons yet.

### Part 3: Publish

Project `Part3.Publish.Api`, http://localhost:5301. No lessons yet.
