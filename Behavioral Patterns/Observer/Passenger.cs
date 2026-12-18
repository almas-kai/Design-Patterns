namespace Observer;

///<summary>
///  A concrete observer. It reacts to a delay by printing a message.
///</summary>
internal sealed class Passenger(string name) : IFlightObserver
{
    public void OnFlightDelayed(Airline airline, string flight, DateTime newDeparture)
    {
        Console.WriteLine($"{name}: {airline.Name} says flight {flight} now departs at {newDeparture:HH:mm}.");
    }
}
