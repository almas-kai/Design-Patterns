using ChainOfResponsibility;
using ChainOfResponsibility.Handlers;

// The client builds the chain and only talks to its first handler.
var authentication = new AuthenticationHandler();
authentication.SetNext(new PathHandler()).SetNext(new MethodHandler());

Request[] requests =
[
    new(Role.Admin, "/", RequestMethod.Get),
    new(Role.Admin, "/history", RequestMethod.Post, "New order. Order ID: 2002"),
    new(Role.Guest, "/", RequestMethod.Get),
    new(Role.Admin, "/nowhere", RequestMethod.Get),
    new(Role.Admin, "/settings", RequestMethod.Post),
    new(Role.Admin, "/history", RequestMethod.Delete)
];

foreach (var request in requests)
{
    var response = authentication.Handle(request);
    Console.WriteLine($"{request.Role} {request.Method} {request.Path}");
    Console.WriteLine($"  {response.Status} by {response.HandledBy ?? "nobody"}: {response.Message}");
}

// The order is the client's choice. Without the authentication handler, guests get through.
var open = new PathHandler();
open.SetNext(new MethodHandler());

Console.WriteLine();
Console.WriteLine($"Without authentication: {open.Handle(new Request(Role.Guest, "/", RequestMethod.Get)).Status}");
