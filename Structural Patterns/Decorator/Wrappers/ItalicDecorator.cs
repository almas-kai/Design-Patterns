using Decorator.PrimaryObject;

namespace Decorator.Wrappers;

///<summary>
///  Concrete Decorator: makes the message italic using ANSI escape codes.
///</summary>
public sealed class ItalicDecorator(IPrinter inner) : PrinterDecorator(inner)
{
    public override void Print(string message) => base.Print($"\e[3m{message}\e[23m");
}
