using Fixture.Modules.Beta.Contracts;

namespace Fixture.Modules.Alpha.Features;

internal sealed class UsesBetaContracts
{
    public BetaDto Create() => new(1);
}
