using Facade;
using Facade.Subsystem;

// Without a facade the client must know every class and the correct order of the calls.
var isp = new Isp();
var router = new Router();
var cable = new Cable();
var server = new WebServer();

isp.Connect();
string packet = router.CreatePacket("funny cat videos");
string sent = cable.Transmit(isp, packet);
Console.WriteLine(server.Handle(sent));

Console.WriteLine();

// With a facade the client makes one call. The subsystem is still available for rare, advanced cases.
var internet = new InternetFacade(new Isp(), new Router(), new Cable(), new WebServer());
Console.WriteLine(internet.Browse("funny cat videos"));
