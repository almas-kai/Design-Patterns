namespace Specification;

///<summary>
///  Simple specification: the product is available.
///</summary>
public sealed class InStockSpecification : Specification<Product>
{
    public override bool IsSatisfiedBy(Product candidate) => candidate.Stock > 0;
}
