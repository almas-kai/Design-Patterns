namespace Visitor;

///<summary>
///  A concrete element. Accept passes this object to the Visit overload for MediumTank.
///</summary>
internal sealed class MediumTank(int health) : Tank(health)
{
    public override void Accept(IVisitor visitor)
    {
        visitor.Visit(this);
    }
}
