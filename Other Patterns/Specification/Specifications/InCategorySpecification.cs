namespace Specification;

///<summary>
///  Parameterized specification: the product belongs to the given category.
///</summary>
public sealed class InCategorySpecification(string category) : Specification<Product>
{
    public override bool IsSatisfiedBy(Product candidate) => candidate.Category == category;
}
