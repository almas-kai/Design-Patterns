using EventBroker;

InMemoryEventBroker broker = new();
OrderService orders = new(broker);
Warehouse warehouse = new(broker);
EmailNotifier email = new(broker);

Console.WriteLine("1. Two subscribers react to the same event:");
orders.Place("Keyboard", 2);

Console.WriteLine("2. The email notifier unsubscribes, only the warehouse reacts:");
email.Dispose();
orders.Place("Mouse", 1);
