using System.Reflection;

using ArchUnitNET.Domain;
using ArchUnitNET.Loader;

using Assembly = System.Reflection.Assembly;

namespace MealPlanner.Architecture.Tests;

internal sealed record Violation(string Type, string DependsOn);

/// <summary>
/// Dependency rules for one solution. The same code checks the real modules and the deliberately broken
/// fixtures, so a rule that stops working fails <see cref="RuleProofTests"/>.
/// </summary>
internal sealed class DependencyRules
{
    private static readonly IReadOnlySet<string> BaseClassLibrary = LoadBaseClassLibraryNames();

    private readonly string _solutionNamespace;
    private readonly string _modulesNamespace;
    private readonly IReadOnlyList<IType> _types;

    public DependencyRules(string solutionNamespace, params Assembly[] assemblies)
    {
        _solutionNamespace = solutionNamespace;
        _modulesNamespace = solutionNamespace + ".Modules";
        _types = [.. new ArchLoader().LoadAssemblies(assemblies).Build().Types];
    }

    /// <summary>
    /// Within the solution, a module may use only itself and Contracts, and Contracts may use only Contracts.
    /// </summary>
    public IReadOnlyList<Violation> ModuleBoundaryViolations() => FindViolations(
        origin => LocateModule(origin) is not null,
        (origin, target) =>
        {
            if (!IsInNamespace(target, _solutionNamespace))
            {
                return true;
            }

            var from = LocateModule(origin)!;
            var to = LocateModule(target);
            return to is not null && (to.IsContracts || (!from.IsContracts && from.Name == to.Name));
        });

    /// <summary>
    /// Domain may use only its own Domain namespace and the .NET base class library. The library is recognised
    /// by assembly, not by namespace, so packages cannot pass by using a "System" namespace.
    /// </summary>
    public IReadOnlyList<Violation> DomainPurityViolations() => FindViolations(
        origin => DomainNamespaceOf(origin) is { } domain && IsInNamespace(origin, domain),
        (origin, target) =>
            BaseClassLibrary.Contains(AssemblyNameOf(target))
            || (AssemblyNameOf(target) == AssemblyNameOf(origin) && IsInNamespace(target, DomainNamespaceOf(origin)!)));

    private Violation[] FindViolations(Func<IType, bool> appliesTo, Func<IType, IType, bool> isAllowed) =>
    [
        .. _types
            .Where(appliesTo)
            .SelectMany(origin => origin.Dependencies
                .Select(dependency => dependency.Target)
                .Where(target => target is not GenericParameter && !isAllowed(origin, target))
                .Select(target => new Violation(origin.FullName, target.FullName)))
            .Distinct(),
    ];

    private string? DomainNamespaceOf(IType type) =>
        LocateModule(type) is { } module ? $"{_modulesNamespace}.{module.Name}.Domain" : null;

    private ModuleLocation? LocateModule(IType type)
    {
        if (!IsInNamespace(type, _modulesNamespace + "."))
        {
            return null;
        }

        var segments = type.Namespace.FullName[(_modulesNamespace.Length + 1)..].Split('.');
        return new ModuleLocation(segments[0], IsContracts: segments.ElementAtOrDefault(1) == "Contracts");
    }

    private static bool IsInNamespace(IType type, string prefix)
    {
        var typeNamespace = type.Namespace.FullName;
        return prefix.EndsWith('.')
            ? typeNamespace.StartsWith(prefix, StringComparison.Ordinal)
            : typeNamespace == prefix || typeNamespace.StartsWith(prefix + ".", StringComparison.Ordinal);
    }

    private static string AssemblyNameOf(IType type) => new AssemblyName(type.Assembly.FullName).Name!;

    private static HashSet<string> LoadBaseClassLibraryNames()
    {
        // The directory of the Microsoft.NETCore.App runtime. ASP.NET Core and Microsoft.Extensions.* live elsewhere.
        var runtimeDirectory = Path.GetDirectoryName(typeof(object).Assembly.Location)!;
        return [.. Directory.EnumerateFiles(runtimeDirectory, "*.dll").Select(path => Path.GetFileNameWithoutExtension(path))];
    }

    private sealed record ModuleLocation(string Name, bool IsContracts);
}
