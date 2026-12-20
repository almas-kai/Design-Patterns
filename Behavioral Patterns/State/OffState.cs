namespace State;

///<summary>
///  A concrete state. The radio is off, so only TurnOn does something.
///</summary>
internal sealed class OffState : IRadioState
{
    public void TurnOn(Radio radio)
    {
        Console.WriteLine("Turning on the radio.");
        radio.TransitionTo(new OnState());
    }

    public void TurnOff(Radio radio)
    {
        Console.WriteLine("The radio is already off.");
    }

    public void Play(Radio radio)
    {
        Console.WriteLine("The radio is off. It can't play music.");
    }
}
