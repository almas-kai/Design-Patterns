namespace State;

///<summary>
///  The state interface. It lists every request the radio can get. The radio is passed in, so a state can switch it to another state.
///</summary>
internal interface IRadioState
{
    void TurnOn(Radio radio);

    void TurnOff(Radio radio);

    void Play(Radio radio);
}
