namespace NullObject;

///<summary>
///  The null object. It is a logger that does nothing. It has no state, so one shared instance is enough.
///</summary>
internal sealed class NullLogger : ILogger
{
    public static readonly NullLogger Instance = new();

    private NullLogger()
    {
    }

    public void Log(string message)
    {
        // Do nothing on purpose.
    }
}
