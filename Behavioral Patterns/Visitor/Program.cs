using Visitor;

List<Tank> tanks = [new LightTank(25), new MediumTank(200), new HeavyTank(300)];

IVisitor report = new ReportVisitor();
IVisitor shell = new ArmorPiercingShellVisitor();

Console.WriteLine("Before the hit:");
foreach (Tank tank in tanks)
{
    tank.Accept(report);
}

Console.WriteLine("Hit:");
foreach (Tank tank in tanks)
{
    tank.Accept(shell);
}

Console.WriteLine("After the hit:");
foreach (Tank tank in tanks)
{
    tank.Accept(report);
}
