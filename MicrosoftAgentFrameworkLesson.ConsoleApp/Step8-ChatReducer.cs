// UseChatReducer() ve ilgili IChatReducer uygulamaları henüz deneysel (experimental)
// olduğu için MEAI001 uyarısını kapatıyoruz.

#pragma warning disable MEAI001

using Microsoft.Extensions.AI;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp
{
    // UseChatReducer: ChatClientBuilder pipeline'ına bir ReducingChatClient ekleyen extension
    // method. ReducingChatClient, GetResponseAsync/GetStreamingResponseAsync her çağrıldığında
    // asıl modele gönderilmeden önce mesaj listesini IChatReducer.ReduceAsync ile küçültür;
    // böylece sohbet geçmişi büyüse bile modele her seferinde daha az mesaj (ve daha az token)
    // gönderilir. Microsoft.Extensions.AI iki hazır IChatReducer sunar:
    //  - MessageCountingChatReducer: sistem mesajını korur, geri kalanından yalnızca en son N
    //    mesajı tutar (kaydırmalı pencere / sliding window mantığı). Sınırın dışında kalan
    //    eski mesajlar tamamen atılır.
    //  - SummarizingChatReducer: eski mesajları bir IChatClient kullanarak özetler; mesaj
    //    sayısı azalırken bağlam (context) büyük ölçüde korunur.
    // Kaynak: https://learn.microsoft.com/en-us/dotnet/ai/ichatclient#chat-reduction-experimental
    // Kaynak: https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.ai.reducingchatclientbuilderextensions.usechatreducer
    // Kaynak: https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.ai.messagecountingchatreducer
    // Kaynak: https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.ai.summarizingchatreducer
    public static class ChatReducerDemo
    {
        public static async Task RunAsync()
        {
            #region Kurulum

            var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY")
                         ?? throw new InvalidOperationException("OPEN_AI_KEY ortam değişkenini ayarlayın.");

            IChatClient baseClient = new OpenAIClient(apiKey)
                .GetChatClient("gpt-4o-mini")
                .AsIChatClient();

            Console.WriteLine("====== UseChatReducer (Sohbet Geçmişini Küçültme) Örneği ======\n");

            #endregion

            #region Örnek 1: MessageCountingChatReducer ile Mesaj Sayısını Sınırlama

            Console.WriteLine("--- Örnek 1: MessageCountingChatReducer ---");

            // Sistem mesajı her zaman korunur; onun dışında en fazla 4 mesaj (yaklaşık son
            // 2 soru-cevap turu) modele gönderilir, sınırın dışında kalan eskiler atılır.
            var countingReducer = new MessageCountingChatReducer(targetCount: 4);

            IChatClient countingClient = baseClient
                .AsBuilder()
                .UseChatReducer(countingReducer)
                .Build();

            List<ChatMessage> history =
            [
                new(ChatRole.System, "Sen kısa ve net cevaplar veren yardımsever bir asistansın.")
            ];

            string[] questions =
            [
                "Merhaba, benim adım Furkan.",
                "En sevdiğim renk mavi.",
                "En sevdiğim programlama dili C#.",
                "Adım neydi?",
                "En sevdiğim rengi hatırlıyor musun?"
            ];

            foreach (var question in questions)
            {
                history.Add(new ChatMessage(ChatRole.User, question));

                // ReducingChatClient bu küçültmeyi her istekte kendi içinde otomatik yapar;
                // burada aynı reducer'ı doğrudan çağırıp modele gerçekte kaç mesaj gideceğini
                // gözlemliyoruz (ağa istek atmadığı için bunu yapmak ücretsizdir).
                var reduced = await countingReducer.ReduceAsync(history, CancellationToken.None);
                Console.WriteLine($"[Yerel geçmiş: {history.Count} mesaj -> Modele giden: {reduced.Count()} mesaj]");

                ChatResponse response = await countingClient.GetResponseAsync(history);
                Console.WriteLine($"S: {question}");
                Console.WriteLine($"C: {response.Text}");
                Console.WriteLine();

                // Not: history burada büyümeye devam eder; reducer yalnızca modele giden
                // isteği küçültür. Yerel belleği de sınırlamak isterseniz history'yi 'reduced'
                // ile değiştirebilirsiniz.
                history.AddMessages(response);
            }

            #endregion

            #region Örnek 2: SummarizingChatReducer ile Eski Mesajları Özetleme

            Console.WriteLine("--- Örnek 2: SummarizingChatReducer ---");

            // Mesaj sayısı (hedef + eşik =) 5'i aştığında en eski mesajlar, verilen chat
            // client kullanılarak tek bir özet mesajına indirgenir. MessageCountingChatReducer'ın
            // aksine bilgi tamamen silinmez, özetlenerek bağlamda kalmaya devam eder.
            /*
             Senin örneğindeki targetCount: 2, threshold: 3 şu anlama geliyor:
            Toplam mesaj sayısı 2 + 3 = 5'i geçene kadar hiçbir şey yapılmaz.
            Mesaj sayısı 5'i aştığı anda reducer devreye girer, eski mesajları özetler ve geçmişi tekrar 2 mesaja (bir özet + varsa system mesajı gibi korunanlar) indirir.
             */
            var summarizingReducer = new SummarizingChatReducer(
                chatClient: baseClient,
                targetCount: 2,
                threshold: 3);

            IChatClient summarizingClient = baseClient
                .AsBuilder()
                .UseChatReducer(summarizingReducer)
                .Build();

            List<ChatMessage> history2 =
            [
                new(ChatRole.System, "Sen kullanıcıyı tanıyan, tutarlı yanıtlar veren bir asistansın.")
            ];

            string[] questions2 =
            [
                "Merhaba, İstanbul'da yaşıyorum.",
                "En büyük hobim kitap okumak.",
                "Geçen ay 5 roman bitirdim.",
                "En sevdiğim yazarı tahmin etmeye çalış.",
                "Nerede yaşadığımı hatırlıyor musun?"
            ];

            foreach (var question in questions2)
            {
                history2.Add(new ChatMessage(ChatRole.User, question));

                Console.WriteLine($"S: {question}");
                ChatResponse response2 = await summarizingClient.GetResponseAsync(history2);
                Console.WriteLine($"C: {response2.Text}");
                Console.WriteLine();

                history2.AddMessages(response2);
            }

            Console.WriteLine($"[Yerel geçmişteki toplam mesaj sayısı: {history2.Count}]");

            #endregion
        }
    }
}