namespace Decorator.PrimaryObject;

///<summary>
///  Concrete Component: the plain printer that writes to the terminal. It knows nothing about decorators.
///</summary>
public sealed class ConsolePrinter : IPrinter
{
    public void Print(string message) => Console.WriteLine(message);
}
