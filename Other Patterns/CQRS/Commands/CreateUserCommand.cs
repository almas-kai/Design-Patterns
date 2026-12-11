namespace CQRS;

internal sealed record CreateUserCommand(string Name, string Email);

internal sealed class CreateUserCommandHandler(WriteDatabase writeDb, ReadDatabase readDb)
    : ICommandHandler<CreateUserCommand, Guid>
{
    public Guid Handle(CreateUserCommand command)
    {
        if (string.IsNullOrWhiteSpace(command.Name))
            throw new ArgumentException("Name can't be empty.");

        var user = new User(Guid.NewGuid(), command.Name, command.Email);
        writeDb.Save(user);

        // Keeping the read side up to date. Real systems usually do this with events, in the background.
        readDb.Save(new UserView(user.Id, $"{user.Name} <{user.Email}>"));

        return user.Id;
    }
}
