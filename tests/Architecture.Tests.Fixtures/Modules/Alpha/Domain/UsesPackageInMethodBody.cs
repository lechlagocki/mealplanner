using Npgsql;

namespace Fixture.Modules.Alpha.Domain;

internal sealed class UsesPackageInMethodBody
{
    public object Create()
    {
        return new NpgsqlConnection();
    }
}
