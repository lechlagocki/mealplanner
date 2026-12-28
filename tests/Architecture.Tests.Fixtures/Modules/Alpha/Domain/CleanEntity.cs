using System.Text.Json;

namespace Fixture.Modules.Alpha.Domain;

// Uses only the base class library and its own namespace. The language features here make the compiler
// generate helper types (state machines, closures, collection and anonymous types), which must not be reported.
internal sealed record CleanEntity(decimal? Amount, DateOnly Day, CleanKind Kind)
{
    private static readonly int[] Weights = [1, 2, 3, 4, 5, 6, 7, 8];

    public IReadOnlyList<int> Numbers => [1, 2, 3];

    public string Describe(string name) => name switch
    {
        "a" => "1",
        "b" => "2",
        "c" => "3",
        "d" => "4",
        "e" => "5",
        "f" => "6",
        "g" => "7",
        "h" => "8",
        _ => JsonSerializer.Serialize(new { name, Day }),
    };

    public async Task<int> SumAsync(IEnumerable<int> values, CancellationToken cancellationToken)
    {
        await Task.Delay(1, cancellationToken);
        return values.Where(value => value > Amount).Concat(Weights).Sum();
    }

    public IEnumerable<T> Repeat<T>(T value)
        where T : struct
    {
        yield return value;
        yield return value;
    }

    public int CountThree() => Count(1, 2, 3);

    private static int Count(params ReadOnlySpan<int> values) => values.Length;
}
