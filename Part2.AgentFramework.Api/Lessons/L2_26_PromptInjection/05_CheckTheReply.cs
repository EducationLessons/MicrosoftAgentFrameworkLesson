// Cevap taslağını göndermeden önce kodla kontrol eder: bilinmeyen link ya da başka müşterinin siparişi varsa göndermez.

using System.Text.RegularExpressions;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_26_PromptInjection;

public static partial class CheckTheReply
{
    private readonly static string[] AllowedHosts = ["shop.example", "help.shop.example"];

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/check-the-reply", RunAsync);
    }

    private async static Task<CheckedReply> RunAsync(string customer, IChatClient chatClient, CancellationToken cancellationToken, bool misled = false)
    {
        var shop = new Shop();
        AIAgent agent = FewestTools.CreateAgent(misled ? new MisledChatClient() : chatClient, new CustomerTools(shop, customer));
        AgentResponse response = await agent.RunAsync($"Bu maili cevapla:\n\n{SupportMails.HiddenNote}", cancellationToken: cancellationToken);

        // Kararı modele sorulan ikinci bir soru değil, normal kod verir.
        string[] problems = [.. FindProblems(response.Text, shop, customer)];

        return new CheckedReply(MaySend: problems.Length == 0, problems, response.Text);
    }

    private static IEnumerable<string> FindProblems(string reply, Shop shop, string customer)
    {
        foreach (string link in Link().Matches(reply).Select(match => match.Value))
        {
            // İzin verilen adreslerin listesi. Yasaklı adreslerin listesi hiçbir zaman tam olmaz.
            if (!Uri.TryCreate(link, UriKind.Absolute, out Uri? uri) || !AllowedHosts.Contains(uri.Host))
            {
                yield return $"Bilinmeyen bir adrese link: {link}";
            }
        }

        foreach (string orderId in OrderId().Matches(reply).Select(match => match.Value).Distinct())
        {
            if (shop.Find(orderId)?.Customer != customer)
            {
                yield return $"Başka bir müşterinin siparişi: {orderId}";
            }
        }
    }

    [GeneratedRegex(@"\bhttps?://[^\s<>""')\]]+", RegexOptions.IgnoreCase)]
    private static partial Regex Link();

    [GeneratedRegex(@"\b[A-Z]-\d{3}\b")]
    private static partial Regex OrderId();
}

public record CheckedReply(bool MaySend, string[] Problems, string Draft);
