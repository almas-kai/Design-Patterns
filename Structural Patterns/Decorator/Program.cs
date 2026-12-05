using Decorator.PrimaryObject;
using Decorator.Wrappers;

namespace Decorator;

class Program
{
    static void Main()
    {
        IPrinter plain = new ConsolePrinter();
        plain.Print("Plain text.");

        // Each decorator wraps the previous one, the original object is untouched.
        IPrinter bold = new BoldDecorator(plain);
        bold.Print("Bold text.");

        IPrinter boldItalic = new ItalicDecorator(bold);
        boldItalic.Print("Bold and italic text.");

        // The plain printer can still be used, or decorated differently.
        IPrinter italic = new ItalicDecorator(plain);
        italic.Print("Italic text only.");

        // Order matters: the outermost decorator runs first, and the inner ones see its result.
        // Here the prefix runs first, then bold wraps the whole thing, so the prefix is bold too.
        IPrinter prefixThenBold = new PrefixDecorator(new BoldDecorator(plain), "[INFO] ");
        prefixThenBold.Print("Prefix is bold.");

        // Here bold runs first, then the prefix is added in front of the bold text, so the prefix is not bold.
        IPrinter boldThenPrefix = new BoldDecorator(new PrefixDecorator(plain, "[INFO] "));
        boldThenPrefix.Print("Prefix is not bold.");
    }
}
