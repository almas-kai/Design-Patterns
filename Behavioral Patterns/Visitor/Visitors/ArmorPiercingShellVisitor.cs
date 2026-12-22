namespace Visitor;

///<summary>
///  A concrete visitor. It is an operation that damages every tank, and the damage depends on the tank type.
///</summary>
internal sealed class ArmorPiercingShellVisitor : IVisitor
{
    public void Visit(LightTank tank)
    {
        Hit(tank, "light", 30);
    }

    public void Visit(MediumTank tank)
    {
        Hit(tank, "medium", 20);
    }

    public void Visit(HeavyTank tank)
    {
        Hit(tank, "heavy", 10);
    }

    private static void Hit(Tank tank, string kind, int damage)
    {
        tank.TakeDamage(damage);
        Console.WriteLine($"The shell hit the {kind} tank for {damage} damage.");
    }
}
