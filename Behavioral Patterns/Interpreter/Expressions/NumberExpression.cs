namespace Interpreter.Expressions;

/// <summary>
/// A terminal expression: a leaf of the tree, with nothing inside it.
/// </summary>
internal sealed class NumberExpression(int value) : IExpression
{
    public int Interpret(Context context) => value;
}
