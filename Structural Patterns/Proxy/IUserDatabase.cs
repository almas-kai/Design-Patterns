namespace Proxy;

///<summary>
///  Subject: the interface shared by the real database and every proxy.
///  Clients depend only on this interface, so they can't tell a proxy from the real object.
///</summary>
public interface IUserDatabase
{
    ///<summary>
    ///  Returns the user stored under <paramref name="id" />.
    ///</summary>
    ///<exception cref="KeyNotFoundException">
    ///  Thrown when there is no user with this <paramref name="id" />.
    ///</exception>
    User Find(int id);

    ///<summary>
    ///  Stores <paramref name="user" /> under <paramref name="id" /> and returns it.
    ///</summary>
    ///<exception cref="ArgumentNullException">
    ///  Thrown when <paramref name="user" /> is <c>null</c>.
    ///</exception>
    ///<exception cref="ArgumentException">
    ///  Thrown when a user with this <paramref name="id" /> already exists.
    ///</exception>
    User Add(int id, User user);
}
