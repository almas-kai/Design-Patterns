namespace State;

///<summary>
///  A concrete state. The radio is playing music. Turning it off stops the music too.
///</summary>
internal sealed class PlayingState : IRadioState
{
    public void TurnOn(Radio radio)
    {
        Console.WriteLine("The radio is already on.");
    }

    public void TurnOff(Radio radio)
    {
        Console.WriteLine("Stopping the music and turning off the radio.");
        radio.TransitionTo(new OffState());
    }

    public void Play(Radio radio)
    {
        Console.WriteLine("The radio is already playing music.");
    }
}
