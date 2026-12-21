namespace Strategy;

///<summary>
///  A concrete strategy. It takes a percentage off the price.
///</summary>
internal sealed class PercentageDiscount(decimal percent) : IDiscountStrategy
{
    public decimal Apply(decimal price)
    {
        return price - price * percent / 100;
    }
}
