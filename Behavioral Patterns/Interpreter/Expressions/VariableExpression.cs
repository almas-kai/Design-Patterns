namespace Interpreter.Expressions;

/// <summary>
/// A terminal expression whose value comes from the context.
/// </summary>
internal sealed class VariableExpression(string name) : IExpression
{
    public int Interpret(Context context) => context.Get(name);
}
