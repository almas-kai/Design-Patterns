namespace ValueProxy;

///<summary>
///  Extension methods that make <see cref="Percentage" /> read like the sentence it stands for:
///  "20.Percent()", "vat.Of(price)", "price.IncreaseBy(vat)". They add no state, so they live outside the struct.
///</summary>
public static class PercentageExtensions
{
    ///<summary>
    ///  Creates a percentage from a number of percent: <c>20.Percent()</c> is 20%.
    ///</summary>
    public static Percentage Percent(this decimal points) => Percentage.FromPoints(points);

    ///<summary>
    ///  Same as the decimal overload. It is needed because the receiver of an extension method is not converted implicitly.
    ///</summary>
    public static Percentage Percent(this int points) => Percentage.FromPoints(points);

    ///<summary>
    ///  The part of <paramref name="value" /> that this percentage stands for: 20% of 80 is 16.
    ///</summary>
    public static decimal Of(this Percentage percentage, decimal value) => value * percentage.Fraction;

    ///<summary>
    ///  The value made larger by the percentage: 80 increased by 20% is 96.
    ///</summary>
    public static decimal IncreaseBy(this decimal value, Percentage percentage) => value + percentage.Of(value);

    ///<summary>
    ///  The value made smaller by the percentage: 80 decreased by 25% is 60.
    ///</summary>
    ///<exception cref="ArgumentOutOfRangeException">
    ///  Thrown when the percentage is negative or over 100%, because the result would be larger than the value or below zero.
    ///</exception>
    public static decimal DecreaseBy(this decimal value, Percentage percentage)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(percentage, 0.Percent());
        ArgumentOutOfRangeException.ThrowIfGreaterThan(percentage, 100.Percent());

        return value - percentage.Of(value);
    }

    ///<summary>
    ///  How big this part is compared with the whole: 30 out of 120 is 25%.
    ///</summary>
    ///<exception cref="ArgumentOutOfRangeException">
    ///  Thrown when <paramref name="whole" /> is zero.
    ///</exception>
    public static Percentage PercentOf(this decimal part, decimal whole)
    {
        ArgumentOutOfRangeException.ThrowIfZero(whole);

        return Percentage.FromFraction(part / whole);
    }
}
