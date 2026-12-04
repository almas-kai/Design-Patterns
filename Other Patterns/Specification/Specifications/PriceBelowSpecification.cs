namespace Specification;

///<summary>
///  Parameterized specification: the product costs less than the given amount.
///</summary>
public sealed class PriceBelowSpecification(decimal maxPrice) : Specification<Product>
{
    public override bool IsSatisfiedBy(Product candidate) => candidate.Price < maxPrice;
}
