namespace Strategy;

///<summary>
///  The context. It holds a discount strategy and delegates the price calculation to it. The client can replace the strategy at any time.
///</summary>
internal sealed class ShoppingCart(decimal subtotal)
{
    private IDiscountStrategy _discount = new NoDiscount();

    public void SetDiscount(IDiscountStrategy discount)
    {
        _discount = discount;
    }

    public decimal GetTotal()
    {
        return _discount.Apply(subtotal);
    }
}
