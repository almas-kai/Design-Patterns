namespace Visitor;

///<summary>
///  A concrete element. Accept passes this object to the Visit overload for LightTank.
///</summary>
internal sealed class LightTank(int health) : Tank(health)
{
    public override void Accept(IVisitor visitor)
    {
        visitor.Visit(this);
    }
}
