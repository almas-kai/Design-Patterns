namespace Proxy;

///<summary>
///  Real subject: the object that does the actual work. It knows nothing about proxies.
///  <see cref="Reads" /> counts the lookups, so the demo can show how many calls got through.
///</summary>
public sealed class UserDatabase : IUserDatabase
{
    private readonly Dictionary<int, User> _users = new();

    public int Reads { get; private set; }

    public User Find(int id)
    {
        Reads++;

        if (!_users.TryGetValue(id, out var user))
        {
            throw new KeyNotFoundException($"There is no user with id {id}.");
        }

        return user;
    }

    public User Add(int id, User user)
    {
        ArgumentNullException.ThrowIfNull(user);

        if (!_users.TryAdd(id, user))
        {
            throw new ArgumentException($"A user with id {id} already exists.", nameof(id));
        }

        return user;
    }
}
