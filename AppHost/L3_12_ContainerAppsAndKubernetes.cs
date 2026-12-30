// Ders 3.12: aynı modelin iki hedefi. "--target kubernetes" bir Helm chart, "--target container-apps" ise Bicep dosyaları üretir.

using Aspire.Hosting.Dotnet;
using Aspire.Hosting.Kubernetes.Resources;
using Azure.Provisioning.AppContainers;

namespace AppHost;

internal static class ContainerAppsAndKubernetes
{
    // Hedef bu dersin değilse false döndürür ve hiçbir şey eklemez.
    public static bool AddLesson312Target(this IDistributedApplicationBuilder builder)
    {
        switch (builder.Configuration["target"])
        {
            case "kubernetes":
                AddKubernetesTarget(builder, AddCityGuide(builder));
                return true;
            case "container-apps":
                AddContainerAppsTarget(builder, AddCityGuide(builder));
                return true;
            default:
                return false;
        }
    }

    private static IResourceBuilder<DotnetProjectResource> AddCityGuide(IDistributedApplicationBuilder builder)
    {
        var openRouterKey = builder.AddParameterFromConfiguration("openrouter-api-key", "OPENROUTER_API_KEY", secret: true);
        var cache = builder.AddRedis("cache");

        return builder.AddDotnetProject("city-guide", "../Part3.Publish.Api/Part3.Publish.Api.csproj")
            .WithReference(cache)
            .WithEnvironment("OpenRouter__ApiKey", openRouterKey)
            // API bu iki ayar olmadan başlamaz (ders 3.5 ve 3.9). Scheduler burada çalışmaz; bu ders onu kullanmaz.
            .WithEnvironment("PublicUrl", "http://localhost:5080")
            .WithEnvironment("ConnectionStrings__durable-task-scheduler", "Endpoint=http://localhost:9;TaskHub=default;Authentication=None")
            // .NET, durma sinyalinden sonra süren cevapları bu kadar saniye bekler. Varsayılan 30 saniyedir.
            .WithEnvironment("ASPNETCORE_SHUTDOWNTIMEOUTSECONDS", "100")
            .WithExternalHttpEndpoints()
            .WithHttpProbe(ProbeType.Liveness, "/3-12/live")
            .WithHttpProbe(ProbeType.Readiness, "/3-12/ready");
    }

    private static void AddKubernetesTarget(IDistributedApplicationBuilder builder, IResourceBuilder<DotnetProjectResource> api)
    {
        builder.AddKubernetesEnvironment("k8s")
            .WithHelm(helm => helm.WithChartName("city-guide"));

        api.PublishAsKubernetesService(service =>
        {
            if (service.Workload is not Deployment deployment)
            {
                return;
            }

            // İki pod. Eski bir pod, ancak yenisi hazır olduktan sonra ayrılır.
            deployment.Spec.Replicas = 2;
            deployment.Spec.Strategy.RollingUpdate.MaxUnavailable = 0;

            // Kubernetes pod'u bu süreden sonra zorla kapatır. Aşağıdaki bekleme ile .NET'in süresinin toplamından uzun olmalıdır.
            deployment.Spec.Template.Spec.TerminationGracePeriodSeconds = 120;

            ContainerV1 container = deployment.Spec.Template.Spec.Containers[0];

            // Pod'un ayrıldığını bütün node'lar öğrenene kadar 5 saniye daha istek al.
            // Aspire 17.0.2 boş handler'ları da yazar, Kubernetes ise yalnızca birini kabul eder. Bu yüzden diğerleri kaldırılır.
            container.Lifecycle = new LifecycleV1
            {
                PreStop = new LifecycleHandlerV1
                {
                    Sleep = new SleepActionV1 { Seconds = 5 },
                    Exec = null!,
                    HttpGet = null!,
                    TcpSocket = null!
                }
            };

            // Aspire 17.0.2 scheme değerini küçük harfle yazar, Kubernetes yalnızca büyük harfi kabul eder.
            container.LivenessProbe!.HttpGet!.Scheme = "HTTP";
            container.ReadinessProbe!.HttpGet!.Scheme = "HTTP";

            // Her node'un 30080 portu bu servise gider. Test cluster'ı için uygundur; production'da ingress kullanın.
            service.Service!.Spec.Type = "NodePort";
            service.Service.Spec.Ports[0].NodePort = 30080;
        });
    }

    private static void AddContainerAppsTarget(IDistributedApplicationBuilder builder, IResourceBuilder<DotnetProjectResource> api)
    {
        builder.AddAzureContainerAppEnvironment("aca");

        api.PublishAsAzureContainerApp((_, app) =>
        {
            // Platform container'ı bu süreden sonra zorla kapatır. .NET'in süresinden uzun olmalıdır.
            app.Template.TerminationGracePeriodSeconds = 120;

            // Kimse soru sormazken replica yoktur ve bu uygulama için ücret oluşmaz. İlk çağıran, container'ın başlamasını bekler.
            app.Template.Scale.MinReplicas = 0;
            app.Template.Scale.MaxReplicas = 5;

            // CPU yerine açık istekleri say: agent çoğunlukla modeli bekler.
            app.Template.Scale.Rules.Add(new ContainerAppScaleRule
            {
                Name = "open-requests",
                Http = new ContainerAppHttpScaleRule { Metadata = { ["concurrentRequests"] = "20" } }
            });
        });
    }
}
