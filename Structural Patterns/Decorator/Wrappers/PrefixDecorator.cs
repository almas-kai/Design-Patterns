using Decorator.PrimaryObject;

namespace Decorator.Wrappers;

///<summary>
///  Concrete Decorator with a parameter: adds a prefix in front of the message.
///</summary>
public sealed class PrefixDecorator(IPrinter inner, string prefix) : PrinterDecorator(inner)
{
    public override void Print(string message) => base.Print($"{prefix}{message}");
}
