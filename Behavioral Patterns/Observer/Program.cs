using Observer;

var airline = new Airline("Air-Top");
var alex = new Passenger("Alex");
var jacob = new Passenger("Jacob");

airline.Subscribe(alex);
airline.Subscribe(jacob);

Console.WriteLine("1. Alex and Jacob are subscribed, both are told:");
airline.DelayFlight("AT-101", new DateTime(2026, 5, 1, 14, 30, 0));

airline.Unsubscribe(jacob);

Console.WriteLine("\n2. Jacob unsubscribed, only Alex is told:");
airline.DelayFlight("AT-101", new DateTime(2026, 5, 1, 15, 15, 0));
