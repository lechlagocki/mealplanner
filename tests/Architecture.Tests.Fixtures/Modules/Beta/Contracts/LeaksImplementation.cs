namespace Fixture.Modules.Beta.Contracts;

public sealed class LeaksImplementation
{
    public object Create() => new BetaService();
}
