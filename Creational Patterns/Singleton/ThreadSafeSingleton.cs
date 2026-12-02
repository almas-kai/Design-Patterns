namespace Singleton;

///<summary>
///  The thread-safe, lazy singleton implementation (double-checked locking).
///</summary>
public sealed class ThreadSafeSingleton
{
    private static volatile ThreadSafeSingleton? _instance;
    private static readonly object _lock = new();

    public Guid Uniqueness { get; private set; } = Guid.NewGuid();

    private ThreadSafeSingleton() { }

    // This is where client code can access our only instance (so-called access point).
    public static ThreadSafeSingleton Instance
    {
        get
        {
            // This first check makes sure to use "lock" infrastructure only when it is necessary.
            if (_instance is null)
            {
                lock (_lock)
                {
                    if (_instance is null)
                    {
                        // Instantiate when requested (lazy initialization).
                        _instance = new ThreadSafeSingleton();
                    }
                }
            }
            return _instance;
        }
    }
}
