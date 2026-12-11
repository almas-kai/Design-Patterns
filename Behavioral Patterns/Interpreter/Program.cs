using Interpreter;
using Interpreter.Expressions;

// 1. A tree built by hand: (2 + 3) * x.
var tree = new MultiplyExpression(
    new AddExpression(new NumberExpression(2), new NumberExpression(3)),
    new VariableExpression("x"));

// The same tree, interpreted with different contexts.
Console.WriteLine($"(2 + 3) * x with x = 4:   {tree.Interpret(new Context().Set("x", 4))}");
Console.WriteLine($"(2 + 3) * x with x = 10:  {tree.Interpret(new Context().Set("x", 10))}");
Console.WriteLine();

// 2. The same kind of tree, built from text.
var prices = new Context().Set("price", 5).Set("quantity", 3).Set("discount", 4);

foreach (var text in new[] { "1 + 2 * 3", "(1 + 2) * 3", "10 - 4 - 3", "price * quantity - discount" })
    Console.WriteLine($"{text,-28}= {Parser.Parse(text).Interpret(prices)}");
Console.WriteLine();

// 3. Mistakes in the text, and in the context.
foreach (var text in new[] { "2 +", "2 $ 3", "(1 + 2", "2 * missing" })
{
    try
    {
        Console.WriteLine(Parser.Parse(text).Interpret(prices));
    }
    catch (Exception e) when (e is FormatException or KeyNotFoundException)
    {
        Console.WriteLine($"{text,-28}-> {e.Message}");
    }
}
