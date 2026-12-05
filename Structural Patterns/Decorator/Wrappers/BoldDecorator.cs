using Decorator.PrimaryObject;

namespace Decorator.Wrappers;

///<summary>
///  Concrete Decorator: makes the message bold using ANSI escape codes.
///</summary>
public sealed class BoldDecorator(IPrinter inner) : PrinterDecorator(inner)
{
    public override void Print(string message) => base.Print($"\e[1m{message}\e[22m");
}
