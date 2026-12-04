namespace AmbientContext;

public interface IClock
{
    DateTime Now { get; }
}

public sealed class SystemClock : IClock
{
    public DateTime Now => DateTime.Now;
}

public sealed class FixedClock(DateTime now) : IClock
{
    public DateTime Now { get; } = now;
}

///<summary>
///  The ambient context: a static access point to the current <see cref="IClock"/>.
///  The default is the real system clock, and it can be replaced for a limited scope.
///</summary>
public static class ClockContext
{
    ///<summary>
    ///  Keeps the override scoped to the current async flow, so parallel code or tests don't affect each other.
    ///</summary>
    private static readonly AsyncLocal<IClock?> _override = new();

    public static IClock Current => _override.Value ?? new SystemClock();

    ///<summary>
    ///  Replaces the clock until the returned scope is disposed, then restores the previous one.
    ///</summary>
    public static IDisposable Use(IClock clock)
    {
        IClock? previous = _override.Value;
        _override.Value = clock;
        return new Scope(previous);
    }

    private sealed class Scope(IClock? previous) : IDisposable
    {
        public void Dispose() => _override.Value = previous;
    }
}
