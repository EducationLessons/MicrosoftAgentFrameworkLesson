// Her metin parçasını çağırana hemen, düz metin olarak gönderir.

namespace Part3.Publish.Api.Lessons.L3_12_ContainerAppsAndKubernetes;

public sealed class StreamedText(IAsyncEnumerable<string> pieces) : IResult
{
    public async Task ExecuteAsync(HttpContext httpContext)
    {
        httpContext.Response.ContentType = "text/plain; charset=utf-8";

        await foreach (string piece in pieces)
        {
            await httpContext.Response.WriteAsync(piece, httpContext.RequestAborted);
            await httpContext.Response.Body.FlushAsync(httpContext.RequestAborted);
        }
    }
}
