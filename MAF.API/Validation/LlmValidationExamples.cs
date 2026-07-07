using System.Net.Mail;
using LLMValidation;
using LLMValidation.Prompts;

namespace MAF.API.Validation;

// ---------------------------------------------------------------------------
// LLMValidator örnekleri (bkz: "AI-Powered Validation in .NET" makalesi)
// Geleneksel validasyon (regex, [Required] vb.) format/yapı kontrolü için
// mükemmeldir; ama "profesyonel ton", "uygunsuz içerik", "dilbilgisi" gibi
// ANLAMSAL kontroller için yetersiz kalır. LLMValidator bu boşluğu
// Microsoft.Extensions.AI üzerinden LLM'lere sorarak doldurur.
// ---------------------------------------------------------------------------

// İstek modelleri
public record ToneCheckRequest(string Content);
public record GrammarCheckRequest(string Content);
public record ReviewRequest(string Comment);
public record BusinessProposalRequest(string Email, string CompanyName, string Content);

public static class LlmValidationExamples
{
    // Program.cs'te tek satırla kayıt: builder.Services.AddLlmValidationExamples()
    public static IServiceCollection AddLlmValidationExamples(this IServiceCollection services)
    {
        // ILLMValidator'ı DI'a ekler. Validator, ClientModelName ile
        // Program.cs'teki keyed chat client'ları ("fast", "smart", "ollama")
        // çözümleyerek LLM çağrısını yapar.
        services.AddLLMValidator();
        return services;
    }

    public static WebApplication MapLlmValidationEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/validate");

        // ---------------------------------------------------------------
        // 1) Serbest prompt ile TON kontrolü
        // Regex ile yazılamayacak bir kural: "iş dili profesyonel mi?"
        // POST /validate/tone  { "content": "..." }
        // ---------------------------------------------------------------
        group.MapPost("/tone", async (ToneCheckRequest request, ILLMValidator validator) =>
        {
            var result = await validator.ValidateAsync(request.Content, new LLMValidationOptions
            {
                // Kuralı düz İngilizce/doğal dille tarif ediyoruz
                ValidationPrompt = "Check if this text uses a professional and appropriate business tone",
                ClientModelName = "fast",  // Program.cs'teki keyed client (gpt-4o-mini)
                MinConfidence = 0.8f,      // Model %80'den az eminse validasyon başarısız sayılır
                ErrorMessage = "Metin profesyonel bir iş diline sahip olmalıdır."
            });

            return result.IsValid
                ? Results.Ok(new { valid = true })
                : Results.BadRequest(new { valid = false, reason = result.Message });
        });

        // ---------------------------------------------------------------
        // 2) Hazır şablon ile DİLBİLGİSİ kontrolü
        // Kütüphanenin built-in prompt şablonları: Fast / Balanced / Accurate
        // POST /validate/grammar  { "content": "..." }
        // ---------------------------------------------------------------
        group.MapPost("/grammar", async (GrammarCheckRequest request, ILLMValidator validator) =>
        {
            var result = await validator.ValidateAsync(request.Content, new LLMValidationOptions
            {
                // Balanced: hız/doğruluk dengesi (Fast = hızlı, Accurate = titiz)
                ValidationPrompt = GrammarValidationPrompts.Balanced,
                ClientModelName = "fast"
            });

            return Results.Ok(new
            {
                valid = result.IsValid,
                message = result.Message,
                rawResponse = result.RawResponse // LLM'in ham JSON cevabı
            });
        });

        // ---------------------------------------------------------------
        // 3) Yorum MODERASYONU — hızlı/ucuz model ile
        // Yüksek hacimli kullanıcı içeriği için keyed "fast" client
        // (gpt-4o-mini) + Fast şablonu kullanılır: maliyet optimizasyonu.
        // POST /validate/review  { "comment": "..." }
        // ---------------------------------------------------------------
        group.MapPost("/review", async (ReviewRequest request, ILLMValidator validator) =>
        {
            var result = await validator.ValidateAsync(request.Comment, new LLMValidationOptions
            {
                ValidationPrompt = AppropriatenessValidationPrompts.Fast,
                ClientModelName = "fast", // Program.cs'teki keyed client (gpt-4o-mini)
                ErrorMessage = "Yorum uygunsuz içerik barındırıyor."
            });

            return result.IsValid
                ? Results.Ok(new { approved = true })
                : Results.BadRequest(new { approved = false, reason = result.Message });
        });

        // ---------------------------------------------------------------
        // 4) GELENEKSEL + SEMANTİK validasyonu birleştirme (best practice)
        // Önce hızlı/ücretsiz format kontrolleri, ancak hepsi geçerse
        // maliyetli LLM çağrısı yapılır.
        // POST /validate/proposal  { "email": "...", "companyName": "...", "content": "..." }
        // ---------------------------------------------------------------
        group.MapPost("/proposal", async (BusinessProposalRequest request, ILLMValidator validator) =>
        {
            var errors = new List<string>();

            // 1. Adım: geleneksel validasyon (hızlı, güvenilir, ücretsiz)
            if (!MailAddress.TryCreate(request.Email, out _))
                errors.Add("Geçerli bir e-posta adresi giriniz.");

            if (string.IsNullOrWhiteSpace(request.CompanyName) || request.CompanyName.Length > 100)
                errors.Add("Şirket adı zorunludur ve en fazla 100 karakter olabilir.");

            if (string.IsNullOrWhiteSpace(request.Content))
                errors.Add("Teklif içeriği boş olamaz.");

            if (errors.Count > 0)
                return Results.BadRequest(new { valid = false, errors });

            // 2. Adım: semantik validasyon (yalnızca format kontrolleri geçince)
            var result = await validator.ValidateAsync(request.Content, new LLMValidationOptions
            {
                ValidationPrompt = "Check for professional tone and appropriate business language. " +
                                   "The text must not contain misleading or exaggerated claims.",
                ClientModelName = "smart", // Kritik içerik için daha güçlü model (gpt-4o)
                MinConfidence = 0.9f,      // Yüksek risk => yüksek güven eşiği
                Temperature = 0.0f,        // Deterministik, tutarlı kararlar
                ErrorMessage = "İş teklifi profesyonel bir dil kullanmalıdır."
            });

            return result.IsValid
                ? Results.Ok(new { valid = true, message = "Teklif geçerli." })
                : Results.BadRequest(new { valid = false, errors = new[] { result.Message } });
        });

        return app;
    }
}
