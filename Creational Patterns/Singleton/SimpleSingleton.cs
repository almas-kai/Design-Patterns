namespace Singleton;

///<summary>
///  The simplest version of singleton: eager initialization through a static field.
///  It is thread-safe, because the runtime runs static field initializers only once.
///  The downside is that the instance is created when the type is initialized (possibly before the first access), even if nobody uses it.
///</summary>
public sealed class SimpleSingleton
{
    private static readonly SimpleSingleton _instance = new();

    public Guid Uniqueness { get; private set; } = Guid.NewGuid();

    private SimpleSingleton() { }

    public static SimpleSingleton Instance => _instance;
}
