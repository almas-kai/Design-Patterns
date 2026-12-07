namespace Facade.Subsystem;

///<summary>
///  Subsystem class: Internet Service Provider. Connects the home network to the global network.
///  Must be connected before anything can be sent.
///</summary>
public sealed class Isp
{
    public bool IsConnected { get; private set; }

    public void Connect()
    {
        IsConnected = true;
        Console.WriteLine("ISP: connected to the internet.");
    }
}
