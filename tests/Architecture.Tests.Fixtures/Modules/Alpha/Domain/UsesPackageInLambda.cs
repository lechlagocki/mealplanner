using Npgsql;

namespace Fixture.Modules.Alpha.Domain;

internal sealed class UsesPackageInLambda
{
    public Func<object> Create(string value) => () => new NpgsqlConnection(value);
}
