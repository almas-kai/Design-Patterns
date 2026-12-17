using NullObject;

Console.WriteLine("1. With a console logger:");
var service = new OrderService(new ConsoleLogger());
service.Place("Phone", 2);

Console.WriteLine("\n2. With the null logger. The service code is the same, the logger prints nothing:");
var quietService = new OrderService(NullLogger.Instance);
int id = quietService.Place("Car", 1);
Console.WriteLine($"Order {id} was placed, and nothing was logged.");
