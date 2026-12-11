namespace Interpreter.Expressions;

internal sealed class SubtractExpression(IExpression left, IExpression right) : IExpression
{
    public int Interpret(Context context) => left.Interpret(context) - right.Interpret(context);
}
