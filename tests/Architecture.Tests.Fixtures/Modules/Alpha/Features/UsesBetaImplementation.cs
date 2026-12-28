using Fixture.Modules.Beta;

namespace Fixture.Modules.Alpha.Features;

internal sealed class UsesBetaImplementation
{
    public object Create() => new BetaService();
}
