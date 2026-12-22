namespace Visitor;

///<summary>
///  A second concrete visitor. It is a new operation added without changing any tank class.
///</summary>
internal sealed class ReportVisitor : IVisitor
{
    public void Visit(LightTank tank)
    {
        Print("Light", tank);
    }

    public void Visit(MediumTank tank)
    {
        Print("Medium", tank);
    }

    public void Visit(HeavyTank tank)
    {
        Print("Heavy", tank);
    }

    private static void Print(string kind, Tank tank)
    {
        Console.WriteLine($"{kind} tank: {(tank.IsDestroyed ? "destroyed" : $"{tank.Health} HP")}");
    }
}
