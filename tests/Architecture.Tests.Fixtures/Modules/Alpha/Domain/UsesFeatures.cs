using Fixture.Modules.Alpha.Features;

namespace Fixture.Modules.Alpha.Domain;

internal sealed class UsesFeatures
{
    public void Accept(PublicHandler handler) => ArgumentNullException.ThrowIfNull(handler);
}
