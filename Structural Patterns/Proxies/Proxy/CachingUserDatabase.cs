namespace Proxy;

///<summary>
///  Caching proxy: remembers the users it has already seen and answers repeated lookups itself.
///  Users are immutable, so a cached one can't go stale. It is not thread-safe, to keep the example short.
///</summary>
public sealed class CachingUserDatabase(IUserDatabase inner) : IUserDatabase
{
    private readonly Dictionary<int, User> _cache = new();

    public User Find(int id)
    {
        if (_cache.TryGetValue(id, out var cached))
        {
            return cached;
        }

        var user = inner.Find(id);
        _cache[id] = user;
        return user;
    }

    public User Add(int id, User user)
    {
        var added = inner.Add(id, user);
        _cache[id] = added;
        return added;
    }
}
