using Decorator.PrimaryObject;

namespace Decorator.Wrappers;

///<summary>
///  Base Decorator: implements the component interface and holds the wrapped printer.
///  By default it just forwards the call, concrete decorators change the message first.
///</summary>
public abstract class PrinterDecorator(IPrinter inner) : IPrinter
{
    public virtual void Print(string message) => inner.Print(message);
}
