namespace Visitor;

///<summary>
///  The visitor interface. It has one Visit overload per concrete tank type.
///</summary>
internal interface IVisitor
{
    void Visit(LightTank tank);

    void Visit(MediumTank tank);

    void Visit(HeavyTank tank);
}
