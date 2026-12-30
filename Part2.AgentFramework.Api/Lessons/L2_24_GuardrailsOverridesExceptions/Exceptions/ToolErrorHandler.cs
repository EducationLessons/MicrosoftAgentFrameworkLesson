// Tool hatasını log'a yazar ve modele, exception yerine işe yarar bir metin verir.

using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_24_GuardrailsOverridesExceptions.Exceptions;

public partial class ToolErrorHandler(ILogger<ToolErrorHandler> logger)
{
    public async ValueTask<object?> HandleAsync(
        FunctionInvocationContext context, Func<FunctionInvocationContext, CancellationToken, ValueTask<object?>> next, CancellationToken cancellationToken)
    {
        try
        {
            return await next(context, cancellationToken);
        }
        // Çağıran iptal ettiyse exception'ı bırak, çalıştırma dursun.
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            LogToolError(exception, context.Function.Name);
            return "Kargo sistemi şu anda çalışmıyor. Bu tool'u yeniden çağırma. Müşteriye 10 dakika sonra yeniden denemesini söyle.";
        }
    }

    [LoggerMessage(LogLevel.Error, "{Tool} tool'u hata verdi")]
    private partial void LogToolError(Exception exception, string tool);
}
