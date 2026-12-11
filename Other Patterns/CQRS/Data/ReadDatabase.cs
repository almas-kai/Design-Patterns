namespace CQRS;

///<summary>
///The read model: a flat shape made for display. Queries return it as it is.
///</summary>
internal sealed record UserView(Guid Id, string DisplayName);

///<summary>
///The database for the read side. Only queries read from it.
///</summary>
internal sealed class ReadDatabase
{
    private readonly Dictionary<Guid, UserView> _views = new();

    public void Save(UserView view) => _views[view.Id] = view;

    public UserView? Find(Guid id) => _views.GetValueOrDefault(id);
}
