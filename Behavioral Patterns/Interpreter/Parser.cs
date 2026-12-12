using Interpreter.Expressions;

namespace Interpreter;

///<summary>
///  Turns text into a tree of expressions. The parser is not the pattern itself:
///  the tree can also be built by hand or by any other tool.
///  Grammar: sum = product (('+' | '-') product)*, product = factor ('*' factor)*,
///  factor = number | name | '(' sum ')'. Because a product is read inside a sum, '*' binds tighter than '+'.
///</summary>
internal sealed class Parser
{
    private readonly string _text;
    private int _position;

    private Parser(string text) => _text = text;

    public static IExpression Parse(string text)
    {
        var parser = new Parser(text);
        var expression = parser.ParseSum();

        if (parser.Peek() != '\0')
            throw new FormatException($"Unexpected '{parser.Peek()}' at position {parser._position}.");

        return expression;
    }

    private IExpression ParseSum()
    {
        var left = ParseProduct();
        while (Peek() is '+' or '-')
        {
            var op = _text[_position++];
            var right = ParseProduct();
            left = op == '+' ? new AddExpression(left, right) : new SubtractExpression(left, right);
        }
        return left;
    }

    private IExpression ParseProduct()
    {
        var left = ParseFactor();
        while (Peek() == '*')
        {
            _position++;
            left = new MultiplyExpression(left, ParseFactor());
        }
        return left;
    }

    private IExpression ParseFactor()
    {
        var c = Peek();

        if (c == '(')
        {
            _position++;
            var inner = ParseSum();
            if (Peek() != ')')
                throw new FormatException($"Expected ')' at position {_position}.");
            _position++;
            return inner;
        }

        if (char.IsDigit(c))
            return new NumberExpression(int.Parse(ReadWhile(char.IsDigit)));

        if (char.IsLetter(c))
            return new VariableExpression(ReadWhile(char.IsLetter));

        throw new FormatException(c == '\0'
            ? "The expression ended too early."
            : $"Unexpected '{c}' at position {_position}.");
    }

    // Skips spaces and returns the next character, or '\0' at the end.
    private char Peek()
    {
        while (_position < _text.Length && _text[_position] == ' ')
            _position++;
        return _position < _text.Length ? _text[_position] : '\0';
    }

    private string ReadWhile(Func<char, bool> condition)
    {
        var start = _position;
        while (_position < _text.Length && condition(_text[_position]))
            _position++;
        return _text[start.._position];
    }
}
