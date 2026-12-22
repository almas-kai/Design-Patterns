namespace TemplateMethod;

///<summary>
///  A concrete class. It parses comma-separated values and requires at least two of them.
///</summary>
internal sealed class CsvImporter : DataImporter
{
    protected override IReadOnlyList<string> Parse(string source)
    {
        return source.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
    }

    protected override bool IsValid(IReadOnlyList<string> rows)
    {
        return rows.Count >= 2;
    }
}
