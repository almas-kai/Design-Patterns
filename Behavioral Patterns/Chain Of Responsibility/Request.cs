namespace ChainOfResponsibility;

public enum Role
{
    Guest,
    Admin
}

public enum RequestMethod
{
    Get,
    Post,
    Delete
}

///<summary>
///  The request that travels along the chain. It is immutable, so no handler can change what the next one sees.
///</summary>
public sealed record Request(Role Role, string Path, RequestMethod Method, string? Data = null);
