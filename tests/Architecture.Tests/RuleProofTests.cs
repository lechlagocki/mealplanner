using System.Reflection;
using System.Xml.Linq;

namespace MealPlanner.Architecture.Tests;

/// <summary>
/// Proves that every rule reports broken code. Without these tests, a rule that never finds anything would
/// look the same as a clean code base.
/// </summary>
public sealed class RuleProofTests
{
    private const string Alpha = "Fixture.Modules.Alpha";
    private const string Beta = "Fixture.Modules.Beta";
    private const string Gamma = "Fixture.Modules.Gamma";

    private static readonly Assembly Fixtures = Assembly.Load("Fixture");
    private static readonly DependencyRules Rules = new("Fixture", Fixtures);

    // The expected lists are complete, so they also prove that allowed code, such as UsesBetaContracts and
    // CleanEntity, is not reported.
    [Fact]
    public void Module_boundary_rule_reports_exactly_the_violations()
    {
        Violation[] expected =
        [
            new($"{Alpha}.Features.UsesBetaImplementation", $"{Beta}.BetaService"),
            new($"{Alpha}.Features.UsesHost", "Fixture.Host.HostService"),
            new($"{Beta}.Contracts.LeaksImplementation", $"{Beta}.BetaService"),
        ];

        AssertSameViolations(expected, Rules.ModuleBoundaryViolations());
    }

    [Fact]
    public void Domain_rule_reports_exactly_the_violations()
    {
        Violation[] expected =
        [
            new($"{Alpha}.Domain.UsesFeatures", $"{Alpha}.Features.PublicHandler"),
            new($"{Alpha}.Domain.UsesInfrastructure", $"{Alpha}.Infrastructure.AlphaStore"),
            new($"{Alpha}.Domain.UsesOwnContracts", $"{Alpha}.Contracts.AlphaDto"),
            new($"{Alpha}.Domain.UsesOtherModuleContracts", $"{Beta}.Contracts.BetaDto"),
            new($"{Alpha}.Domain.UsesAspNetCore", "Microsoft.AspNetCore.Http.HttpContext"),
            new($"{Alpha}.Domain.UsesExtensionsLogging", "Microsoft.Extensions.Logging.ILogger"),
            new($"{Alpha}.Domain.UsesPackageInMethodBody", "Npgsql.NpgsqlConnection"),
            new($"{Alpha}.Domain.UsesPackageAsGenericArgument", "Npgsql.NpgsqlConnection"),
            new($"{Alpha}.Domain.UsesPackageInLambda", "Npgsql.NpgsqlConnection"),
            new($"{Alpha}.Domain.UsesSpoofedSystemNamespace", "System.Spoof.Fake"),
        ];

        AssertSameViolations(expected, Rules.DomainPurityViolations());
    }

    [Fact]
    public void Public_surface_rule_reports_public_types_other_than_the_registration_class() =>
        Assert.Equal(
            [$"{Alpha}.AlphaModule+Nested is public", $"{Alpha}.Features.PublicHandler is public"],
            PublicSurfaceOf(Alpha));

    [Fact]
    public void Public_surface_rule_reports_a_missing_registration_class() =>
        Assert.Equal([$"{Beta}.BetaModule is missing"], PublicSurfaceOf(Beta));

    [Fact]
    public void Public_surface_rule_reports_a_registration_class_that_is_not_static() =>
        Assert.Equal([$"{Gamma}.GammaModule is not static"], PublicSurfaceOf(Gamma));

    [Theory]
    [InlineData("../../MealPlanning/MealPlanning/MealPlanning.csproj")]
    [InlineData(@"..\..\MealPlanning\MealPlanning\MealPlanning.csproj")]
    [InlineData("../../../Api/Api.csproj")]
    public void Project_reference_rule_reports_implementation_projects(string path) =>
        Assert.Equal([path], ProjectReferenceRule.Violations(ProjectWithReference(path)));

    [Fact]
    public void Project_reference_rule_allows_contracts_projects() =>
        Assert.Empty(ProjectReferenceRule.Violations(ProjectWithReference("../../Recipes/Recipes.Contracts/Recipes.Contracts.csproj")));

    // All fixture modules share one assembly, so this selects what would be a module's own assembly.
    private static IEnumerable<string> PublicSurfaceOf(string moduleNamespace) =>
        PublicSurfaceRule.Violations(
            moduleNamespace,
            Fixtures.GetExportedTypes().Where(type =>
                $"{type.Namespace}.".StartsWith($"{moduleNamespace}.", StringComparison.Ordinal)
                && type.Namespace != $"{moduleNamespace}.Contracts"))
        .Order(StringComparer.Ordinal);

    private static XDocument ProjectWithReference(string path) =>
        new(new XElement("Project", new XElement("ItemGroup", new XElement("ProjectReference", new XAttribute("Include", path)))));

    private static void AssertSameViolations(IEnumerable<Violation> expected, IEnumerable<Violation> actual) =>
        Assert.Equal(expected.OrderBy(Key, StringComparer.Ordinal), actual.OrderBy(Key, StringComparer.Ordinal));

    private static string Key(Violation violation) => $"{violation.Type} -> {violation.DependsOn}";
}
