namespace Specification;

///<summary>
///  The base of every specification: one business rule that answers "does this object satisfy it?".
///  It also provides <c>And</c>, <c>Or</c> and <c>Not</c> to combine rules into bigger ones.
///</summary>
public abstract class Specification<T>
{
    public abstract bool IsSatisfiedBy(T candidate);

    public Specification<T> And(Specification<T> other) => new AndSpecification<T>(this, other);

    public Specification<T> Or(Specification<T> other) => new OrSpecification<T>(this, other);

    public Specification<T> Not() => new NotSpecification<T>(this);
}

///<summary>
///  Composite specification: satisfied when both parts are satisfied.
///</summary>
public sealed class AndSpecification<T>(Specification<T> left, Specification<T> right) : Specification<T>
{
    public override bool IsSatisfiedBy(T candidate) => left.IsSatisfiedBy(candidate) && right.IsSatisfiedBy(candidate);
}

///<summary>
///  Composite specification: satisfied when at least one part is satisfied.
///</summary>
public sealed class OrSpecification<T>(Specification<T> left, Specification<T> right) : Specification<T>
{
    public override bool IsSatisfiedBy(T candidate) => left.IsSatisfiedBy(candidate) || right.IsSatisfiedBy(candidate);
}

///<summary>
///  Composite specification: satisfied when the inner one is not.
///</summary>
public sealed class NotSpecification<T>(Specification<T> inner) : Specification<T>
{
    public override bool IsSatisfiedBy(T candidate) => !inner.IsSatisfiedBy(candidate);
}
