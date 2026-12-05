namespace Decorator.PrimaryObject;

///<summary>
///  Component: the interface shared by the real printer and all of its decorators.
///</summary>
public interface IPrinter
{
    ///<summary>
    ///  Prints the message.
    ///</summary>
    void Print(string message);
}
