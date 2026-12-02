namespace Singleton;

///<summary>
///  The modern singleton: <see cref="Lazy{T}"/> handles both laziness and thread safety.
///</summary>
public sealed class ModernSingleton
{
    private static readonly Lazy<ModernSingleton> _instance = new(() => new ModernSingleton());

    public Guid UniqueField { get; private set; }

    public static ModernSingleton Instance => _instance.Value;

    private ModernSingleton()
    {
        UniqueField = Guid.NewGuid();
    }
}
