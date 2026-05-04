using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
using System.ComponentModel;

/// <summary>
/// Annotations örneği.
/// MCP içerik bloklarına Annotations ekleyerek hangi rolün (User/Assistant) bu içeriği
/// göreceğini ve içeriğin önceliğini (0.0–1.0) belirleyebilirsiniz.
///
/// Annotations özellikleri:
///   - Audience : Role[]  — içeriğin hedeflediği roller (Role.User, Role.Assistant)
///   - Priority : float   — 0.0 (düşük) ile 1.0 (yüksek) arası öncelik değeri
/// </summary>
internal class AnnotatedContentTools
{
    [McpServerTool]
    [Description("Asistan için yüksek öncelikli sistem notu döner (Audience: Assistant, Priority: 1.0).")]
    public static TextContentBlock GetAssistantNote()
    {
        return new TextContentBlock
        {
            Text = "SİSTEM NOTU: Bu yanıt gizli bilgi içermektedir. Kullanıcıyla doğrudan paylaşmayın.",
            Annotations = new Annotations
            {
                Audience = [Role.Assistant],
                Priority = 1.0f              // En yüksek öncelik
            }
        };
    }

    [McpServerTool]
    [Description("Kullanıcıya yönelik düşük öncelikli bilgi notu döner (Audience: User, Priority: 0.3).")]
    public static TextContentBlock GetUserHint()
    {
        return new TextContentBlock
        {
            Text = "İpucu: Daha fazla bilgi için yardım komutunu kullanabilirsiniz.",
            Annotations = new Annotations
            {
                Audience = [Role.User],
                Priority = 0.3f              // Düşük öncelik — ek bilgi niteliğinde
            }
        };
    }

    [McpServerTool]
    [Description("Hem kullanıcı hem asistana yönelik, orta öncelikli bir uyarı mesajı döner.")]
    public static TextContentBlock GetSharedWarning()
    {
        return new TextContentBlock
        {
            Text = "UYARI: Bu işlem geri alınamaz. Devam etmeden önce verilerinizi yedekleyin.",
            Annotations = new Annotations
            {
                Audience = [Role.User, Role.Assistant],
                Priority = 0.8f              // Yüksek ama maksimum değil
            }
        };
    }

    [McpServerTool]
    [Description("İstenen öncelik seviyesine göre açıklamalı bir içerik bloğu döner.")]
    public static TextContentBlock GetPrioritizedContent(
        [Description("Öncelik seviyesi: 'low' (0.2), 'medium' (0.5) veya 'high' (0.9)")] string priority = "medium",
        [Description("Hedef kitle: 'user', 'assistant' veya 'both'")] string audience = "both")
    {
        float priorityValue = priority.ToLowerInvariant() switch
        {
            "low"  => 0.2f,
            "high" => 0.9f,
            _      => 0.5f
        };

        Role[] roles = audience.ToLowerInvariant() switch
        {
            "user"      => [Role.User],
            "assistant" => [Role.Assistant],
            _           => [Role.User, Role.Assistant]
        };

        return new TextContentBlock
        {
            Text = $"İçerik önceliği: {priority} ({priorityValue:F1}), Hedef: {audience}",
            Annotations = new Annotations
            {
                Audience = roles,
                Priority = priorityValue
            }
        };
    }
}
