namespace Adapter;

///<summary>
///  Object adapter: implements our interface and wraps the incompatible class (composition).
///</summary>
public class ThirdPartyCatalogAdapter(ThirdPartyCatalog catalog) : IProductImporter
{
    public List<AutoPart> GetAutoParts()
    {
        // The conversion: third-party shape -> our shape.
        return catalog.FetchItems()
            .Select(item => new AutoPart(item.Title, int.Parse(item.Qty), item.PriceInCents / 100m))
            .ToList();
    }
}
