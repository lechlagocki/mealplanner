using System.Reflection;
using System.Xml.Linq;

namespace MealPlanner.Architecture.Tests;

/// <summary>Applies the rules to the real modules.</summary>
public sealed class ModuleRulesTests
{
    private static readonly string[] Modules = ["Households", "MealPlanning", "Recipes", "Shopping"];

    private static readonly string ModulesDirectory = Path.Combine(FindRepositoryRoot(), "src", "Modules");

    private static readonly DependencyRules Rules = new(
        "MealPlanner",
        [.. Modules.Select(LoadImplementation), .. Modules.Select(LoadContracts)]);

    public static TheoryData<string> ModuleNames => [.. Modules];

    // Without this guard, a new or renamed module could silently escape every rule below.
    [Fact]
    public void Every_module_directory_is_covered()
    {
        var directories = Directory.GetDirectories(ModulesDirectory).Select(Path.GetFileName).Order(StringComparer.Ordinal);

        Assert.Equal(Modules, directories);
        Assert.Equal(Modules.Length * 2, ModuleProjects().Length);
    }

    [Fact]
    public void Modules_use_each_other_only_through_contracts() => Assert.Empty(Rules.ModuleBoundaryViolations());

    [Fact]
    public void Domain_uses_only_itself_and_the_base_class_library() => Assert.Empty(Rules.DomainPurityViolations());

    [Fact]
    public void Module_projects_reference_only_contracts_projects() =>
        Assert.Empty(ModuleProjects().SelectMany(path =>
            ProjectReferenceRule.Violations(XDocument.Load(path)).Select(reference => $"{Path.GetFileName(path)} -> {reference}")));

    [Theory]
    [MemberData(nameof(ModuleNames))]
    public void Registration_class_is_the_only_public_type(string module) =>
        Assert.Empty(PublicSurfaceRule.Violations($"MealPlanner.Modules.{module}", LoadImplementation(module).GetExportedTypes()));

    private static Assembly LoadImplementation(string module) => Assembly.Load($"MealPlanner.Modules.{module}");

    private static Assembly LoadContracts(string module) => Assembly.Load($"MealPlanner.Modules.{module}.Contracts");

    private static string[] ModuleProjects() =>
        Directory.GetFiles(ModulesDirectory, "*.csproj", SearchOption.AllDirectories);

    private static string FindRepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "MealPlanner.slnx")))
        {
            directory = directory.Parent;
        }

        return directory?.FullName ?? throw new InvalidOperationException("MealPlanner.slnx was not found.");
    }
}
