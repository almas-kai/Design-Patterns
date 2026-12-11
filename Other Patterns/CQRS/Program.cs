using CQRS;

var writeDb = new WriteDatabase();
var readDb = new ReadDatabase();

var createUser = new CreateUserCommandHandler(writeDb, readDb);
var renameUser = new RenameUserCommandHandler(writeDb, readDb);
var getUser = new GetUserQueryHandler(readDb);

var id = createUser.Handle(new CreateUserCommand("Alice", "alice@example.com"));
Console.WriteLine($"Created a user, ID: {id}");
Console.WriteLine($"Query: {getUser.Handle(new GetUserQuery(id))?.DisplayName}");

renameUser.Handle(new RenameUserCommand(id, "Alice Smith"));
Console.WriteLine($"After rename: {getUser.Handle(new GetUserQuery(id))?.DisplayName}");

try
{
    createUser.Handle(new CreateUserCommand(" ", "nobody@example.com"));
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Command rejected: {ex.Message}");
}
