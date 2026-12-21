namespace Strategy;

///<summary>
///  A concrete strategy. It takes a fixed amount off the price, but never goes below zero.
///</summary>
internal sealed class FixedAmountDiscount(decimal amount) : IDiscountStrategy
{
    public decimal Apply(decimal price)
    {
        return Math.Max(0, price - amount);
    }
}
