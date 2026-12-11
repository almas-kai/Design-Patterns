namespace ChainOfResponsibility.Handlers;

///<summary>
///  Does the actual work for the methods it knows. It passes any other method on, and if nobody follows, the chain ends unhandled.
///</summary>
public sealed class MethodHandler : Handler
{
    protected override Response? Process(Request request) => request.Method switch
    {
        RequestMethod.Get => Response.Ok($"Returning the results for '{request.Path}'."),
        RequestMethod.Post when string.IsNullOrEmpty(request.Data) => Response.Rejected("Cannot post data that doesn't exist."),
        RequestMethod.Post => Response.Ok($"Posting the data: {request.Data}."),
        _ => null
    };
}
