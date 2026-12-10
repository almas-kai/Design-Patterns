using System.Globalization;

namespace ValueProxy;

///<summary>
///  Value proxy: a small immutable type that stands in for a plain number and gives it a meaning.
///  A <see cref="decimal" /> can mean "0.2" or "20" or "20 percent". A <see cref="Percentage" /> can only mean one thing.
///  The value is stored as a fraction (50% is 0.5), so the type is never mixed up with a plain ratio.
///  Any value is allowed, including negative ones and ones over 100%, because "grew by 150%" is a valid statement.
///  <c>default(Percentage)</c> is 0%.
///</summary>
public readonly record struct Percentage : IComparable<Percentage>
{
    private Percentage(decimal fraction)
    {
        Fraction = fraction;
    }

    ///<summary>
    ///  The value as a fraction: 0.5 for 50%.
    ///</summary>
    public decimal Fraction { get; }

    ///<summary>
    ///  The value in percent: 50 for 50%.
    ///</summary>
    public decimal Points => Fraction * 100;

    public static Percentage FromFraction(decimal fraction) => new(fraction);

    public static Percentage FromPoints(decimal points) => new(points / 100);

    public int CompareTo(Percentage other) => Fraction.CompareTo(other.Fraction);

    public static bool operator <(Percentage left, Percentage right) => left.CompareTo(right) < 0;

    public static bool operator >(Percentage left, Percentage right) => left.CompareTo(right) > 0;

    public static bool operator <=(Percentage left, Percentage right) => left.CompareTo(right) <= 0;

    public static bool operator >=(Percentage left, Percentage right) => left.CompareTo(right) >= 0;

    public static Percentage operator +(Percentage left, Percentage right) => new(left.Fraction + right.Fraction);

    public static Percentage operator -(Percentage left, Percentage right) => new(left.Fraction - right.Fraction);

    public override string ToString() => Points.ToString("0.##", CultureInfo.InvariantCulture) + "%";
}
