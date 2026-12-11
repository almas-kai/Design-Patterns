namespace ChainOfResponsibility.Handlers;

///<summary>
///  Rejects guests, passes everyone else on.
///</summary>
public sealed class AuthenticationHandler : Handler
{
    protected override Response? Process(Request request) =>
        request.Role == Role.Admin
            ? null
            : Response.Rejected($"A {request.Role} is not allowed here.");
}
