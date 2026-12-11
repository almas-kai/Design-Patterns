namespace Interpreter;

/// <summary>
/// The context: the values of the variables. The same expression tree gives different results for different contexts.
/// </summary>
internal sealed class Context
{
    private readonly Dictionary<string, int> _variables = [];

    public Context Set(string name, int value)
    {
        _variables[name] = value;
        return this;
    }

    public int Get(string name) =>
        _variables.TryGetValue(name, out var value)
            ? value
            : throw new KeyNotFoundException($"Variable '{name}' is not defined.");
}
