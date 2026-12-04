namespace Adapter;

///<summary>
///  The third-party model. It knows nothing about our <see cref="AutoPart"/>, and its shape is different:
///  other names, the quantity is a string, and the price is in cents.
///</summary>
public class ThirdPartyPart
{
    public string Title { get; init; } = "";
    public string Qty { get; init; } = "";
    public long PriceInCents { get; init; }
}
