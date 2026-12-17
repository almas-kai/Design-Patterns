namespace NullObject;

///<summary>
///  The abstraction the client depends on. A real logger and the null logger both implement it.
///</summary>
internal interface ILogger
{
    void Log(string message);
}
