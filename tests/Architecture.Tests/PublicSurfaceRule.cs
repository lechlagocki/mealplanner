namespace MealPlanner.Architecture.Tests;

internal static class PublicSurfaceRule
{
    /// <summary>
    /// The only public type of a module implementation is its static registration class, "&lt;Name&gt;Module".
    /// </summary>
    public static IReadOnlyList<string> Violations(string moduleNamespace, IEnumerable<Type> publicTypes)
    {
        var registrationName = $"{moduleNamespace}.{moduleNamespace.Split('.')[^1]}Module";
        var types = publicTypes.ToList();
        var registration = types.Find(type => type.FullName == registrationName);

        var violations = types.Where(type => type != registration).Select(type => $"{type.FullName} is public").ToList();
        if (registration is null)
        {
            violations.Add($"{registrationName} is missing");
        }
        else if (registration is not { IsAbstract: true, IsSealed: true })
        {
            violations.Add($"{registrationName} is not static");
        }

        return violations;
    }
}
