namespace Singleton;

///<summary>
///  Monostate (Borg): clients can create as many instances as they want, but all of them share the same static state.
///</summary>
public class MonostateConfig
{
    private static readonly object _lock = new();
    private static string _theme = "light";

    public string Theme
    {
        get { lock (_lock) { return _theme; } }
        set { lock (_lock) { _theme = value; } }
    }
}
