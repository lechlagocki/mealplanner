using Npgsql;

namespace Fixture.Modules.Alpha.Domain;

internal sealed class UsesPackageAsGenericArgument
{
    public List<NpgsqlConnection> Connections { get; } = [];
}
