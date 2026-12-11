namespace CQRS;

///<summary>
///The write model: the full data, as the business keeps it.
///</summary>
internal sealed record User(Guid Id, string Name, string Email);

///<summary>
///The database for the write side. Only commands use it.
///</summary>
internal sealed class WriteDatabase
{
    private readonly Dictionary<Guid, User> _users = new();

    public void Save(User user) => _users[user.Id] = user;

    public User Get(Guid id) =>
        _users.TryGetValue(id, out var user)
            ? user
            : throw new KeyNotFoundException($"User {id} does not exist.");
}
