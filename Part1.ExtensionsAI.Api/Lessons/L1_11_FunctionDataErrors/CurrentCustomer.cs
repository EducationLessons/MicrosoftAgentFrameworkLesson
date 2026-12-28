using System.Security.Claims;

namespace Part1.ExtensionsAI.Api.Lessons.L1_11_FunctionDataErrors;

// One object per HTTP request. It reads the customer from the sign-in cookie.
public class CurrentCustomer(IHttpContextAccessor httpContextAccessor)
{
    public string Id => httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new InvalidOperationException("Nobody is signed in.");
}
