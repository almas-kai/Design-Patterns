using System.Text.Json;

namespace TemplateMethod;

///<summary>
///  A concrete class. It parses a JSON array of strings, keeps the default validation, and uses the empty hook to report the result.
///</summary>
internal sealed class JsonImporter : DataImporter
{
    protected override IReadOnlyList<string> Parse(string source)
    {
        return JsonSerializer.Deserialize<string[]>(source) ?? [];
    }

    protected override void OnImported(int count)
    {
        Console.WriteLine($"Hook: {count} JSON rows imported.");
    }
}
