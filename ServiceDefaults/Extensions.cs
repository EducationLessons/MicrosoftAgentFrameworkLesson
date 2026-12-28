using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;

namespace ServiceDefaults;

// Ortak Aspire servislerini ekler: service discovery, dayanıklılık (resilience), health check'ler ve OpenTelemetry.
// Bu proje, solution'ınızdaki her servis projesi tarafından referans alınmalıdır.
// Bu projenin kullanımı hakkında daha fazla bilgi için bkz. https://aka.ms/aspire/service-defaults
public static class Extensions
{
    private const string HealthEndpointPath = "/health";
    private const string AlivenessEndpointPath = "/alive";

    public static void AddServiceDefaults(this IHostApplicationBuilder builder)
    {
        builder.ConfigureOpenTelemetry();

        builder.AddDefaultHealthChecks();

        builder.Services.AddServiceDiscovery();

        builder.Services.ConfigureHttpClientDefaults(http =>
        {
            // Resilience'ı varsayılan olarak aç
            http.AddStandardResilienceHandler();

            // Service discovery'yi varsayılan olarak aç
            http.AddServiceDiscovery();
        });
    }

    private static void ConfigureOpenTelemetry(this IHostApplicationBuilder builder)
    {
        builder.Logging.AddOpenTelemetry(logging =>
        {
            logging.IncludeFormattedMessage = true;
            logging.IncludeScopes = true;
        });

        builder.Services.AddOpenTelemetry()
            .WithMetrics(metrics =>
            {
                metrics.AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddRuntimeInstrumentation();
            })
            .WithTracing(tracing =>
            {
                tracing.AddSource(builder.Environment.ApplicationName)
                    .AddAspNetCoreInstrumentation(options =>
                        // Health check isteklerini tracing dışında tut
                        options.Filter = context =>
                            !context.Request.Path.StartsWithSegments(HealthEndpointPath)
                            && !context.Request.Path.StartsWithSegments(AlivenessEndpointPath)
                    )
                    // gRPC instrumentation'ı etkinleştirmek için aşağıdaki satırı yorumdan çıkarın (OpenTelemetry.Instrumentation.GrpcNetClient paketi gerekir)
                    //.AddGrpcClientInstrumentation()
                    .AddHttpClientInstrumentation();
            });

        builder.AddOpenTelemetryExporters();
    }

    private static void AddOpenTelemetryExporters(this IHostApplicationBuilder builder)
    {
        var useOtlpExporter = !string.IsNullOrWhiteSpace(builder.Configuration["OTEL_EXPORTER_OTLP_ENDPOINT"]);

        if (useOtlpExporter)
        {
            builder.Services.AddOpenTelemetry().UseOtlpExporter();
        }
    }

    private static void AddDefaultHealthChecks(this IHostApplicationBuilder builder)
    {
        builder.Services.AddHealthChecks()
            // Uygulamanın yanıt verdiğinden emin olmak için varsayılan bir liveness kontrolü ekle
            .AddCheck("self", () => HealthCheckResult.Healthy(), ["live"]);
    }

    // ASP.NET Core, SSE yanıtına charset yazmaz. Rider'ın HTTP istemcisi bu durumda Türkçe karakterleri bozar.
    public static void UseUtf8ServerSentEvents(this WebApplication app)
    {
        app.Use((context, next) =>
        {
            context.Response.OnStarting(() =>
            {
                if (context.Response.ContentType == "text/event-stream")
                {
                    context.Response.ContentType = "text/event-stream; charset=utf-8";
                }

                return Task.CompletedTask;
            });

            return next(context);
        });
    }

    public static void MapDefaultEndpoints(this WebApplication app)
    {
        // Development dışı ortamlardaki uygulamalara health check endpoint'leri eklemenin güvenlik etkileri vardır.
        // Bu endpoint'leri development dışı ortamlarda etkinleştirmeden önce ayrıntılar için bkz. https://aka.ms/aspire/healthchecks
        if (app.Environment.IsDevelopment())
        {
            // Uygulamanın başladıktan sonra trafik almaya hazır sayılması için tüm health check'ler geçmelidir
            app.MapHealthChecks(HealthEndpointPath);

            // Uygulamanın canlı sayılması için yalnızca "live" etiketli health check'ler geçmelidir
            app.MapHealthChecks(AlivenessEndpointPath, new HealthCheckOptions
            {
                Predicate = r => r.Tags.Contains("live")
            });
        }
    }
}
