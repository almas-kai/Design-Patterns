namespace NullObject;

///<summary>
///  A real logger. It writes each message to the console.
///</summary>
internal sealed class ConsoleLogger : ILogger
{
    public void Log(string message)
    {
        Console.WriteLine($"[log] {message}");
    }
}
