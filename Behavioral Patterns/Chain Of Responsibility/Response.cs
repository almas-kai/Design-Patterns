namespace ChainOfResponsibility;

public enum ResponseStatus
{
    Handled,
    Rejected,
    Unhandled
}

///<summary>
///  What the chain returns. The client learns whether the request was handled, rejected, or reached the end of the chain,
///  and which handler decided it.
///</summary>
public sealed record Response(ResponseStatus Status, string Message, string? HandledBy = null)
{
    public static Response Ok(string message) => new(ResponseStatus.Handled, message);

    public static Response Rejected(string message) => new(ResponseStatus.Rejected, message);

    ///<summary>
    ///  The answer when every handler passed the request on.
    ///</summary>
    public static Response Unhandled => new(ResponseStatus.Unhandled, "No handler took the request.");
}
