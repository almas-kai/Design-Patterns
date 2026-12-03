namespace Adapter;

// The interface our system works with (the "target").
public interface IProductImporter
{
    List<AutoPart> GetAutoParts();
}
