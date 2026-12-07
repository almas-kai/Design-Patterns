namespace Facade.Subsystem;

///<summary>
///  Subsystem class: moves a packet to the other side and brings the reply back.
///  Needs a connected ISP, otherwise it throws.
///</summary>
public sealed class Cable
{
    public string Transmit(Isp isp, string packet)
    {
        if (!isp.IsConnected)
        {
            throw new InvalidOperationException("The ISP is not connected.");
        }

        Console.WriteLine($"Cable: transmitting {packet}.");
        return packet;
    }
}
