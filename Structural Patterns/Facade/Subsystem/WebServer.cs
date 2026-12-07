namespace Facade.Subsystem;

///<summary>
///  Subsystem class: receives a packet and produces a response.
///</summary>
public sealed class WebServer
{
    public string Handle(string packet)
    {
        Console.WriteLine($"WebServer: handling {packet}.");
        return $"Results for {packet}";
    }
}
