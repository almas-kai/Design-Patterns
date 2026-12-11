namespace Interpreter.Expressions;

internal sealed class MultiplyExpression(IExpression left, IExpression right) : IExpression
{
    public int Interpret(Context context) => left.Interpret(context) * right.Interpret(context);
}
