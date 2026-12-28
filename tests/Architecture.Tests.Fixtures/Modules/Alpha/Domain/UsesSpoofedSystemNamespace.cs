using System.Spoof;

namespace Fixture.Modules.Alpha.Domain;

internal sealed class UsesSpoofedSystemNamespace
{
    public object Create() => new Fake();
}
