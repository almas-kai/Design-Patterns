namespace Visitor;

///<summary>
///  A concrete element. Accept passes this object to the Visit overload for HeavyTank.
///</summary>
internal sealed class HeavyTank(int health) : Tank(health)
{
    public override void Accept(IVisitor visitor)
    {
        visitor.Visit(this);
    }
}
