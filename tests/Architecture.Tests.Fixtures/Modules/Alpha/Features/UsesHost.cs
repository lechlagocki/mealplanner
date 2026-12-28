using Fixture.Host;

namespace Fixture.Modules.Alpha.Features;

internal sealed class UsesHost
{
    public object Create() => new HostService();
}
