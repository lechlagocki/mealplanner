using Fixture.Modules.Beta.Contracts;

namespace Fixture.Modules.Alpha.Domain;

internal sealed class UsesOtherModuleContracts
{
    public BetaDto? Dto { get; set; }
}
