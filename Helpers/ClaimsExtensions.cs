using System.Security.Claims;

namespace KlinikWeb.Helpers;

public static class ClaimsExtensions
{
    public static int? PatientId(this ClaimsPrincipal user)
        => int.TryParse(user.FindFirst("PatientId")?.Value, out var id) ? id : null;
}
