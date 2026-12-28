using Microsoft.AspNetCore.Http;

namespace Fixture.Modules.Alpha.Domain;

internal sealed class UsesAspNetCore
{
    public void Accept(HttpContext context) => ArgumentNullException.ThrowIfNull(context);
}
