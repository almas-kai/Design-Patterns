using Proxy;

// The real object, and a stack of proxies around it: logging -> caching -> real database.
// The client code below only sees IUserDatabase.
var real = new UserDatabase();
IUserDatabase database = new LoggingUserDatabase(new CachingUserDatabase(real), Console.WriteLine);

Console.WriteLine("--- Logging and caching proxies ---");
real.Add(1, new User("Almas", 22)); // stored behind the proxies, so the cache starts empty
database.Find(1);
database.Find(1);
Console.WriteLine($"Finds that reached the real database: {real.Reads}");

try
{
    database.Find(404);
}
catch (KeyNotFoundException)
{
    Console.WriteLine("The failure was logged and then passed on to the caller.");
}

Console.WriteLine();
Console.WriteLine("--- Protection proxy ---");
IUserDatabase reader = new ProtectedUserDatabase(real, UserRole.Reader);
IUserDatabase admin = new ProtectedUserDatabase(real, UserRole.Admin);

Console.WriteLine($"Reader finds: {reader.Find(1)}");

try
{
    reader.Add(2, new User("Alex", 100));
}
catch (UnauthorizedAccessException ex)
{
    Console.WriteLine($"Reader can't add: {ex.Message}");
}

Console.WriteLine($"Admin adds: {admin.Add(2, new User("Alex", 100))}");
