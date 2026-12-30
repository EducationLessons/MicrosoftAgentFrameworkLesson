// Metindeki ve cevaptaki telefon numaralarını maskeler. Asıl mesajları değiştirmez, kopyalarını döndürür.

using System.Text.RegularExpressions;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_24_GuardrailsOverridesExceptions.ResultOverrides;

internal static partial class PhoneMask
{
    public static string Mask(string text) => PhoneNumber().Replace(text, "***-****");

    // Yalnızca metni değiştirir. Tool çağrıları ve tool sonuçları korunur.
    public static IList<ChatMessage> Mask(IEnumerable<ChatMessage> messages) => [.. messages.Select(Mask)];

    private static ChatMessage Mask(ChatMessage message)
    {
        // Clone mesajı kopyalar ama ikisi aynı Contents listesini paylaşır. Bu yüzden kopyaya kendi listesini ver.
        ChatMessage copy = message.Clone();
        copy.Contents = [.. message.Contents.Select(content => content is TextContent text ? new TextContent(Mask(text.Text)) : content)];
        return copy;
    }

    [GeneratedRegex(@"\b\d{3}-\d{4}\b")]
    private static partial Regex PhoneNumber();
}
