using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var builder = Host.CreateApplicationBuilder(args);

// Configure all logs to go to stderr (stdout is used for the MCP protocol messages).
builder.Logging.AddConsole(o => o.LogToStandardErrorThreshold = LogLevel.Trace);

// Add the MCP services: the transport to use (stdio) and the tools to register.
builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithTools<RandomNumberTools>()
    .WithTools<ExchangeRateTools>()
    .WithTools<TextContentTools>()
    .WithTools<ImageContentTools>()
    .WithTools<AudioContentTools>()
    .WithTools<EmbeddedResourceTools>()
    .WithTools<MixedContentTools>()
    .WithTools<AnnotatedContentTools>()
    .WithTools<ToolErrorTools>()
    .WithTools<McpExceptionTools>()
    .WithTools<ProtocolErrorTools>()
    .WithTools<CancellationTools>()
    .WithTools<LoggingTools>()
    .WithResources<AppConfigResources>()
    .WithResources<UserProfileResources>()
    .WithResources<ProductCatalogResources>()
    .WithPrompts<BasicPrompts>()
    .WithPrompts<CodeAssistantPrompts>()
    .WithPrompts<RichContentPrompts>();

await builder.Build().RunAsync();
