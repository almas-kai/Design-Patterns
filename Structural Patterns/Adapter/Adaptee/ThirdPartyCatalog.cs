namespace Adapter;

///<summary>
///  The third-party class (the "adaptee"). Imagine we can't change it. Its interface is incompatible with <see cref="IProductImporter"/>.
///</summary>
public class ThirdPartyCatalog
{
    public ThirdPartyPart[] FetchItems()
    {
        return
        [
            new ThirdPartyPart { Title = "Seats", Qty = "10", PriceInCents = 5000 },
            new ThirdPartyPart { Title = "Accumulator", Qty = "20", PriceInCents = 3500 }
        ];
    }
}
