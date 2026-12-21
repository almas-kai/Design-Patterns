namespace Strategy;

///<summary>
///  The strategy interface. Every discount algorithm implements it, so the cart can use any of them the same way.
///</summary>
internal interface IDiscountStrategy
{
    decimal Apply(decimal price);
}
