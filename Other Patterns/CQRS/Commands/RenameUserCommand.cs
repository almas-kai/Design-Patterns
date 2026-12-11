namespace CQRS;

internal sealed record RenameUserCommand(Guid UserId, string NewName);

internal sealed class RenameUserCommandHandler(WriteDatabase writeDb, ReadDatabase readDb)
    : ICommandHandler<RenameUserCommand>
{
    public void Handle(RenameUserCommand command)
    {
        if (string.IsNullOrWhiteSpace(command.NewName))
            throw new ArgumentException("Name can't be empty.");

        var user = writeDb.Get(command.UserId) with { Name = command.NewName };
        writeDb.Save(user);
        readDb.Save(new UserView(user.Id, $"{user.Name} <{user.Email}>"));
    }
}
