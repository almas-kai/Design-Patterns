namespace ChainOfResponsibility.Handlers;

///<summary>
///  Handler: holds the link to the next handler and does the forwarding.
///  A concrete handler only decides: return a response to stop the chain, or <c>null</c> to pass the request on.
///</summary>
public abstract class Handler
{
    private Handler? _next;

    ///<summary>
    ///  Sets the next handler and returns it, so a chain can be written in one line:
    ///  <c>first.SetNext(second).SetNext(third)</c>.
    ///</summary>
    public Handler SetNext(Handler next)
    {
        ArgumentNullException.ThrowIfNull(next);

        _next = next;
        return next;
    }

    ///<summary>
    ///  Handles the request, or passes it on. Returns <see cref="Response.Unhandled" /> when the chain ends without an answer.
    ///</summary>
    public Response Handle(Request request)
    {
        ArgumentNullException.ThrowIfNull(request);

        var response = Process(request);

        if (response is not null)
        {
            return response with { HandledBy = GetType().Name };
        }

        return _next?.Handle(request) ?? Response.Unhandled;
    }

    ///<summary>
    ///  Returns a response to stop the chain, or <c>null</c> to let the next handler try.
    ///</summary>
    protected abstract Response? Process(Request request);
}
