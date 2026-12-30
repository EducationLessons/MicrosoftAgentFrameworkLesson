// Tool sonucunu modele gitmeden önce maskeler ve aslını log'a yazar.

using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_24_GuardrailsOverridesExceptions.ResultOverrides;

public partial class ToolResultMask(ILogger<ToolResultMask> logger)
{
    public async ValueTask<object?> MaskAsync(
        FunctionInvocationContext context, Func<FunctionInvocationContext, CancellationToken, ValueTask<object?>> next, CancellationToken cancellationToken)
    {
        object? original = await next(context, cancellationToken);
        string text = original?.ToString() ?? "";

        // Log artık kişisel veri içerir. Kimin okuyabileceğini ve ne kadar saklanacağını sınırlayın.
        LogOriginal(context.Function.Name, context.CallContent.CallId, text);

        return PhoneMask.Mask(text);
    }

    [LoggerMessage(LogLevel.Information, "{Tool} ({CallId}) sonucunun aslı: {Result}")]
    private partial void LogOriginal(string tool, string callId, string result);
}
