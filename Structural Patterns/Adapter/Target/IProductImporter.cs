namespace Adapter;

///<summary>
///  The interface our system works with (the "target").
///</summary>
public interface IProductImporter
{
    List<AutoPart> GetAutoParts();
}
