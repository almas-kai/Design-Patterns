using Facade.Subsystem;

namespace Facade;

///<summary>
///  Facade: one simple method over the subsystem. It knows the correct order of the calls,
///  connects the ISP only when needed, and passes the data between the classes.
///  The subsystem is injected, so it can be replaced or faked in tests.
///</summary>
public sealed class InternetFacade(Isp isp, Router router, Cable cable, WebServer server)
{
    public string Browse(string query)
    {
        if (!isp.IsConnected)
        {
            isp.Connect();
        }

        string packet = router.CreatePacket(query);
        string sent = cable.Transmit(isp, packet);
        return server.Handle(sent);
    }
}
