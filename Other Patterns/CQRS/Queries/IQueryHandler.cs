namespace CQRS;

internal interface IQueryHandler<in TQuery, out TResult>
{
    TResult Handle(TQuery query);
}
