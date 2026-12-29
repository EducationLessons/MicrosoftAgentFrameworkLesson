// Oturum açmış müşterinin ID'sini tool'lara sunan servisi tanımlar.

using System.Security.Claims;

namespace Part1.ExtensionsAI.Api.Lessons.L1_11_FunctionDataErrors.DataAccess;

// HTTP isteği başına bir nesne. Müşteriyi oturum cookie'sinden okur.
public class CurrentCustomer(IHttpContextAccessor httpContextAccessor)
{
    public string Id => httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new InvalidOperationException("Oturum açmış kimse yok.");
}
