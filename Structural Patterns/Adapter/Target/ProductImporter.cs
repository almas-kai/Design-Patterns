namespace Adapter;

// Our system's own implementation of the target interface.
public class ProductImporter : IProductImporter
{
    public List<AutoPart> GetAutoParts()
    {
        return
        [
            new AutoPart("Engine", 10, 10000.00m),
            new AutoPart("Windshield", 5, 100.00m)
        ];
    }
}
