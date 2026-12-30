// Ders 3.10: "aspire publish" ve "aspire deploy" için model. Redis, API'nin iki container'ı ve önlerinde bir gateway.

using Aspire.Hosting.Dotnet;
using Aspire.Hosting.Yarp;
using Yarp.ReverseProxy.Configuration;

namespace AppHost;

internal static class ContainersWithAspire
{
    public static void AddLesson310Containers(this IDistributedApplicationBuilder builder)
    {
        builder.AddDockerComposeEnvironment("maf-course")
            .ConfigureComposeFile(file =>
            {
                // Dashboard'u ve gateway'i ağdaki herkes değil, yalnızca bu bilgisayar açabilir.
                file.Services["maf-course-dashboard"].Ports = ["127.0.0.1:18888:18888"];
                file.Services["gateway"].Ports = ["127.0.0.1:8310:5000"];
            });

        var openRouterKey = builder.AddParameterFromConfiguration("openrouter-api-key", "OPENROUTER_API_KEY", secret: true);

        var cache = builder.AddRedis("cache")
            .PublishAsDockerComposeService((_, service) => service.Healthcheck = new()
            {
                Test = ["CMD-SHELL", "REDISCLI_AUTH=$$REDIS_PASSWORD redis-cli ping | grep PONG"],
                Interval = "5s",
                Timeout = "3s",
                Retries = 5,
                StartPeriod = "5s"
            });

        var api1 = AddApi("api-1");
        var api2 = AddApi("api-2");

        // Dışarıya açık tek adres. Her isteği, hazır olan sıradaki container'a gönderir.
        builder.AddYarp("gateway")
            .WithHostPort(8310)
            .WithExternalHttpEndpoints()
            .WithReference(api1)
            .WithReference(api2)
            .WaitFor(api1)
            .WaitFor(api2)
            .WithConfiguration(yarp =>
            {
                var instances = yarp.AddCluster("api", [api1.GetEndpoint("http"), api2.GetEndpoint("http")])
                    .WithLoadBalancingPolicy("RoundRobin")
                    .WithHealthCheckConfig(new HealthCheckConfig
                    {
                        Active = new ActiveHealthCheckConfig { Enabled = true, Path = "/3-10/ready" }
                    });
                yarp.AddRoute("/3-10/{**rest}", instances);
            });

        IResourceBuilder<DotnetProjectResource> AddApi(string name) =>
            builder.AddDotnetProject(name, "../Part3.Publish.Api/Part3.Publish.Api.csproj")
                .WithEnvironment("OpenRouter__ApiKey", openRouterKey)
                // API bu iki ayar olmadan başlamaz (ders 3.5 ve 3.9). Scheduler burada çalışmaz; container'lar onu kullanmaz.
                .WithEnvironment("PublicUrl", "http://localhost:8310")
                .WithEnvironment("ConnectionStrings__durable-task-scheduler", "Endpoint=http://localhost:9;TaskHub=default;Authentication=None")
                .WithReference(cache)
                .WaitFor(cache)
                .PublishAsDockerComposeService((_, service) =>
                {
                    service.Hostname = name;
                    service.Restart = "unless-stopped";
                    service.DependsOn["cache"].Condition = "service_healthy";
                });
    }
}
