namespace State;

///<summary>
///  The context. It holds the current state and forwards every request to it. The state decides what happens and which state comes next.
///</summary>
internal sealed class Radio
{
    private IRadioState _state = new OffState();

    public void TurnOn()
    {
        _state.TurnOn(this);
    }

    public void TurnOff()
    {
        _state.TurnOff(this);
    }

    public void Play()
    {
        _state.Play(this);
    }

    public void TransitionTo(IRadioState state)
    {
        _state = state;
    }
}
