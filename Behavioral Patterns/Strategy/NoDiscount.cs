namespace Strategy;

///<summary>
///  A concrete strategy. It returns the price unchanged.
///</summary>
internal sealed class NoDiscount : IDiscountStrategy
{
    public decimal Apply(decimal price)
    {
        return price;
    }
}
