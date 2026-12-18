namespace Observer;

///<summary>
///  The subject (publisher). It keeps a list of observers and notifies all of them when a flight is delayed.
///</summary>
internal sealed class Airline(string name)
{
    private readonly List<IFlightObserver> _observers = [];

    public string Name { get; } = name;

    public void Subscribe(IFlightObserver observer)
    {
        if (!_observers.Contains(observer))
        {
            _observers.Add(observer);
        }
    }

    public void Unsubscribe(IFlightObserver observer)
    {
        _observers.Remove(observer);
    }

    public void DelayFlight(string flight, DateTime newDeparture)
    {
        // Loop over a copy, so an observer can unsubscribe while it is being notified.
        foreach (IFlightObserver observer in _observers.ToArray())
        {
            observer.OnFlightDelayed(this, flight, newDeparture);
        }
    }
}
