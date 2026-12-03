namespace Adapter;

class Program
{
    static void Main()
    {
        PrintParts(new ProductImporter());
        PrintParts(new ThirdPartyCatalogAdapter(new ThirdPartyCatalog()));
    }

    // The client only knows IProductImporter, it doesn't care where the parts come from.
    static void PrintParts(IProductImporter importer)
    {
        foreach (AutoPart part in importer.GetAutoParts())
        {
            Console.WriteLine(part);
        }
    }
}
