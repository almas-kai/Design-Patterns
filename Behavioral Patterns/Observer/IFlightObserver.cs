namespace Observer;

///<summary>
///  The observer interface. Subscribers implement it to be told when a flight is delayed.
///</summary>
internal interface IFlightObserver
{
    void OnFlightDelayed(Airline airline, string flight, DateTime newDeparture);
}
