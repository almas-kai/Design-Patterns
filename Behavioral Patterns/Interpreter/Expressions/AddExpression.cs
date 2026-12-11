namespace Interpreter.Expressions;

/// <summary>
/// A non-terminal expression: it is made of two other expressions.
/// </summary>
internal sealed class AddExpression(IExpression left, IExpression right) : IExpression
{
    public int Interpret(Context context) => left.Interpret(context) + right.Interpret(context);
}
