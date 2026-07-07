using System.Diagnostics;
using Microsoft.Extensions.AI;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp
{
    // ChatClientBuilder.Use: IChatClient pipeline'ına ara (intermediate) bir istemci veya
    // istek/yanıt işleyen bir delege ekleyen genel (generic) extension method'tur.
    // UseLogging, UseDistributedCache, UseFunctionInvocation gibi hazır "Use*" metotlarının
    // hepsi aslında bu Use metodunu kullanarak yazılmıştır; kendi middleware'inizi yazmak
    // istediğinizde de aynı yöntemi izlersiniz. İki temel kullanım şekli vardır:
    //  - Use(Func<IChatClient, IChatClient>): Genellikle DelegatingChatClient'tan türeyen
    //    kendi IChatClient sınıfınızı pipeline'a ekler (bkz. Örnek 1).
    //  - Use(sharedFunc): Yeni bir sınıf yazmadan, doğrudan bir delege (lambda) ile isteğin
    //    öncesine/sonrasına kod eklemenizi sağlar (bkz. Örnek 2).
    // Kaynak: https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.ai.chatclientbuilder.use
    // Kaynak: https://learn.microsoft.com/en-us/dotnet/ai/ichatclient#custom-ichatclient-middleware
    public static class UseMethodDemo
    {
        // Örnek 1'de kullanılacak basit middleware: her isteğin ne kadar sürdüğünü ölçüp
        // konsola yazar. DelegatingChatClient, override edilmeyen tüm üyeleri otomatik
        // olarak innerClient'a yönlendirir; biz yalnızca GetResponseAsync'i override ediyoruz.
        private sealed class TimingChatClient(IChatClient innerClient) : DelegatingChatClient(innerClient)
        {
            public override async Task<ChatResponse> GetResponseAsync(
                IEnumerable<ChatMessage> messages,
                ChatOptions? options = null,
                CancellationToken cancellationToken = default)
            {
                var stopwatch = Stopwatch.StartNew();
                ChatResponse response = await base.GetResponseAsync(messages, options, cancellationToken)
                    .ConfigureAwait(false);

                Console.WriteLine($"[TimingChatClient] İstek {stopwatch.ElapsedMilliseconds} ms sürdü.");
                return response;
            }
        }

        public static async Task RunAsync()
        {
            #region Kurulum
            var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY")
                         ?? throw new InvalidOperationException("OPEN_AI_KEY ortam değişkenini ayarlayın.");

            IChatClient baseClient = new OpenAIClient(apiKey)
                .GetChatClient("gpt-4o-mini")
                .AsIChatClient();

            Console.WriteLine("====== ChatClientBuilder.Use Örneği ======\n");
            #endregion

            #region Örnek 1: Use(Func<IChatClient, IChatClient>) ile Özel Middleware Ekleme
            Console.WriteLine("--- Örnek 1: Use(Func<IChatClient, IChatClient>) ---");

            // Use, verdiğimiz fabrika (factory) fonksiyonunu çağırıp döndürdüğü IChatClient'ı
            // pipeline'a ekler. Burada yukarıda tanımladığımız TimingChatClient'ı ekliyoruz.
            IChatClient timedClient = baseClient
                .AsBuilder()
                .Use(inner => new TimingChatClient(inner))
                .Build();

            ChatResponse response1 = await timedClient.GetResponseAsync("Merhaba! Kendini tek cümleyle tanıt.");
            Console.WriteLine($"Yanıt: {response1.Text}\n");
            #endregion

            #region Örnek 2: Use(sharedFunc) ile Yeni Sınıf Yazmadan Delege Tabanlı Middleware
            Console.WriteLine("--- Örnek 2: Use ile Delege (Lambda) Tabanlı Middleware ---");

            // Yeni bir sınıf yazmak yerine, isteğin öncesinde/sonrasında çalışacak kodu
            // doğrudan bir lambda ile de tanımlayabiliriz. "next" parametresi pipeline'daki
            // bir sonraki adımı temsil eder (en sonunda gerçek modele ulaşır) ve yanıtın
            // üretilmesi için mutlaka çağrılmalıdır.
            IChatClient loggedClient = baseClient
                .AsBuilder()
                .Use(async (messages, options, next, cancellationToken) =>
                {
                    Console.WriteLine($"[Öncesi] Gönderilen mesaj sayısı: {messages.Count()}");
                    await next(messages, options, cancellationToken);
                    Console.WriteLine("[Sonrası] Yanıt modelden alındı.");
                })
                .Build();

            ChatResponse response2 = await loggedClient.GetResponseAsync(
                "Bugün İstanbul'da hava nasıl olabilir? Tahmini bir cevap ver.");
            Console.WriteLine($"Yanıt: {response2.Text}");
            #endregion
        }
    }
}
