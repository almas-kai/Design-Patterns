namespace State;

///<summary>
///  A concrete state. The radio is on but silent. It can start playing or be turned off.
///</summary>
internal sealed class OnState : IRadioState
{
    public void TurnOn(Radio radio)
    {
        Console.WriteLine("The radio is already on.");
    }

    public void TurnOff(Radio radio)
    {
        Console.WriteLine("Turning off the radio.");
        radio.TransitionTo(new OffState());
    }

    public void Play(Radio radio)
    {
        Console.WriteLine("Playing music.");
        radio.TransitionTo(new PlayingState());
    }
}
