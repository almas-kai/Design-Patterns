namespace Proxy;

///<summary>
///  Protection proxy: checks the caller's role before it lets a call through.
///  Everyone can read, only admins can add.
///</summary>
public sealed class ProtectedUserDatabase(IUserDatabase inner, UserRole role) : IUserDatabase
{
    public User Find(int id) => inner.Find(id);

    public User Add(int id, User user)
    {
        if (role != UserRole.Admin)
        {
            throw new UnauthorizedAccessException("Only admins can add users.");
        }

        return inner.Add(id, user);
    }
}
