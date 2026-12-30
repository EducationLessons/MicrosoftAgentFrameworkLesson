// Üç örneğin de kullandığı sınıf: YAML dosyasını yükler, çalıştırır ve istenen C# fonksiyonlarını çağırır.

using System.Diagnostics;
using System.Text.Json;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Agents.AI.Workflows.Declarative;
using Microsoft.Agents.AI.Workflows.Declarative.Events;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_33_DeclarativeWorkflows;

internal sealed class YamlWorkflows(IHostEnvironment environment, ILoggerFactory loggerFactory)
{
    // ServiceDefaults, uygulamanın adını taşıyan kaynaktan gelen trace'leri zaten dışa aktarır.
    private readonly static ActivitySource Source = new(typeof(YamlWorkflows).Assembly.GetName().Name!);

    // Dosyayı her çalıştırmada yeniden okur. Böylece değişen dosya, uygulama yeniden başlamadan geçerli olur.
    public Workflow Load<TInput>(string fileName) where TInput : notnull
    {
        var options = new DeclarativeWorkflowOptions(new LocalConversations())
        {
            LoggerFactory = loggerFactory,
            TelemetryActivitySource = Source
        };

        string path = Path.Combine(environment.ContentRootPath, "Lessons", "L2_33_DeclarativeWorkflows", fileName);

        return DeclarativeWorkflowBuilder.Build<TInput>(path, options);
    }

    // YAML dosyası yalnızca bu listedeki fonksiyonları çağırabilir.
    public async Task<YamlRun> RunAsync<TInput>(string fileName, TInput input, AIFunction[] functions, CancellationToken cancellationToken) where TInput : notnull
    {
        List<string> steps = [];
        List<string> messages = [];

        await using StreamingRun run = await InProcessExecution.RunStreamingAsync(Load<TInput>(fileName), input, cancellationToken: cancellationToken);

        await foreach (WorkflowEvent workflowEvent in run.WatchStreamAsync(cancellationToken))
        {
            switch (workflowEvent)
            {
                case DeclarativeActionInvokedEvent action:
                    steps.Add(action.ActionId);
                    break;

                // Workflow burada durur ve fonksiyonun sonucu gelene kadar bekler.
                case RequestInfoEvent question:
                    await run.SendResponseAsync(await CallFunctionAsync(question.Request, functions, cancellationToken));
                    break;

                case MessageActivityEvent message:
                    messages.Add(message.Message);
                    break;

                case WorkflowErrorEvent error:
                    throw new InvalidOperationException($"'{fileName}' dosyasındaki workflow hata verdi.", error.Exception);
            }
        }

        return new YamlRun(steps, messages);
    }

    private async static Task<ExternalResponse> CallFunctionAsync(ExternalRequest request, AIFunction[] functions, CancellationToken cancellationToken)
    {
        request.TryGetDataAs(out ExternalInputRequest? input);
        FunctionCallContent call = input!.AgentResponse.Messages.SelectMany(message => message.Contents).OfType<FunctionCallContent>().Single();

        AIFunction function = functions.FirstOrDefault(function => function.Name == call.Name)
            ?? throw new InvalidOperationException($"YAML dosyası bilinmeyen bir fonksiyon çağırıyor: '{call.Name}'.");
        object? result = await function.InvokeAsync(new AIFunctionArguments(call.Arguments), cancellationToken);

        // Workflow, JSON metnini okur. Böylece sipariş, alanları olan bir kayda dönüşür.
        var content = new FunctionResultContent(call.CallId, JsonSerializer.Serialize(result));

        return request.CreateResponse(new ExternalInputResponse(new ChatMessage(ChatRole.Tool, [content])));
    }
}

public record YamlRun(List<string> Steps, List<string> Messages);
