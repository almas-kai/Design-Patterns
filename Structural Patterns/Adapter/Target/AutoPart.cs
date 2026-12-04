namespace Adapter;

///<summary>
///  Our own model.
///</summary>
public class AutoPart(string name, int amount, decimal price)
{
    public string Name { get; set; } = name;
    public int Amount { get; set; } = amount;
    public decimal Price { get; set; } = price;

    public override string ToString() => $"{Name} {Amount} {Price:F2}";
}
