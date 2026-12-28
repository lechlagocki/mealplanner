using System.Xml.Linq;

namespace MealPlanner.Architecture.Tests;

internal static class ProjectReferenceRule
{
    /// <summary>
    /// A module project may reference only Contracts projects. The compiler drops unused references from the
    /// assembly, so the dependency rules cannot see a reference that is declared but not used yet.
    /// </summary>
    public static IReadOnlyList<string> Violations(XDocument project) =>
    [
        .. project.Descendants("ProjectReference")
            .Select(reference => (string?)reference.Attribute("Include") ?? string.Empty)
            .Where(path => !path.EndsWith(".Contracts.csproj", StringComparison.OrdinalIgnoreCase)),
    ];
}
