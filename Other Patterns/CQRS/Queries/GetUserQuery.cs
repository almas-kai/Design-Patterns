namespace CQRS;

internal sealed record GetUserQuery(Guid UserId);

internal sealed class GetUserQueryHandler(ReadDatabase readDb) : IQueryHandler<GetUserQuery, UserView?>
{
    public UserView? Handle(GetUserQuery query) => readDb.Find(query.UserId);
}
