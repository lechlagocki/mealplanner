using Microsoft.Extensions.Logging;

namespace Fixture.Modules.Alpha.Domain;

internal sealed class UsesExtensionsLogging(ILogger logger)
{
    private readonly ILogger _logger = logger;

    public bool HasLogger => _logger is not null;
}
