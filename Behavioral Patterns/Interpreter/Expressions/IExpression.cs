namespace Interpreter.Expressions;

/// <summary>
/// One node of the syntax tree. Every node knows how to compute its own value.
/// </summary>
internal interface IExpression
{
    int Interpret(Context context);
}
