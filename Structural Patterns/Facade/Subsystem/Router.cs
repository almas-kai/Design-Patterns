namespace Facade.Subsystem;

///<summary>
///  Subsystem class: turns a request into a packet addressed for the network.
///</summary>
public sealed class Router
{
    public string CreatePacket(string request)
    {
        Console.WriteLine($"Router: created a packet for \"{request}\".");
        return $"packet[{request}]";
    }
}
