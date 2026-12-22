namespace TemplateMethod;

///<summary>
///  The abstract class. Import is the template method: it fixes the order of the steps. Subclasses fill in the steps that differ and may override the hooks.
///</summary>
internal abstract class DataImporter
{
    // The template method. It is not virtual, so subclasses can't change the order.
    public void Import(string source)
    {
        Console.WriteLine($"{GetType().Name}: importing.");

        var rows = Parse(source);

        if (!IsValid(rows))
        {
            Console.WriteLine("Invalid data, nothing saved.");
            return;
        }

        Save(rows);
        OnImported(rows.Count);
    }

    // Abstract step: every subclass must provide it.
    protected abstract IReadOnlyList<string> Parse(string source);

    // Hook with a default: a subclass may replace it.
    protected virtual bool IsValid(IReadOnlyList<string> rows)
    {
        return rows.Count > 0;
    }

    // Fixed step: the same for all subclasses.
    private static void Save(IReadOnlyList<string> rows)
    {
        Console.WriteLine($"Saved {rows.Count} rows: {string.Join(" | ", rows)}");
    }

    // Empty hook: a subclass may use it, and nothing breaks if it doesn't.
    protected virtual void OnImported(int count)
    {
    }
}
