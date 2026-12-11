namespace ChainOfResponsibility.Handlers;

///<summary>
///  Rejects paths the application does not know, passes known ones on.
///</summary>
public sealed class PathHandler : Handler
{
    private static readonly HashSet<string> ValidPaths = ["/", "/history", "/settings"];

    protected override Response? Process(Request request) =>
        ValidPaths.Contains(request.Path)
            ? null
            : Response.Rejected($"The path '{request.Path}' does not exist.");
}
