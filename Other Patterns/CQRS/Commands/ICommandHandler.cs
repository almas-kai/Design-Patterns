namespace CQRS;

internal interface ICommandHandler<in TCommand>
{
    void Handle(TCommand command);
}

internal interface ICommandHandler<in TCommand, out TResult>
{
    TResult Handle(TCommand command);
}
