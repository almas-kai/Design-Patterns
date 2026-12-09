namespace Proxy;

///<summary>
///  Logging proxy: records every call, its result, and its failure, then passes the call on.
///  It receives any <see cref="IUserDatabase" />, so it works with the real database or with another proxy.
///</summary>
public sealed class LoggingUserDatabase(IUserDatabase inner, Action<string> log) : IUserDatabase
{
    public User Find(int id) => Run($"Find({id})", () => inner.Find(id));

    public User Add(int id, User user) => Run($"Add({id}, {user})", () => inner.Add(id, user));

    private User Run(string call, Func<User> action)
    {
        log(call);

        try
        {
            var result = action();
            log($"{call} -> {result}");
            return result;
        }
        catch (Exception ex)
        {
            log($"{call} failed: {ex.GetType().Name}");
            throw;
        }
    }
}
