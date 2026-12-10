using ValueProxy;

var vat = 20.Percent();
decimal price = 80m;

Console.WriteLine($"{vat} of {price} = {vat.Of(price):0.##}");
Console.WriteLine($"{price} increased by {vat} = {price.IncreaseBy(vat):0.##}");
Console.WriteLine($"{price} decreased by 25% = {price.DecreaseBy(25.Percent()):0.##}");
Console.WriteLine($"30 out of 120 = {30m.PercentOf(120m)}");

// Two ways to write the same value give equal percentages, and they compare like numbers.
Console.WriteLine($"50% == 0.5 as a fraction: {50.Percent() == Percentage.FromFraction(0.5m)}");
Console.WriteLine($"10% < 20%: {10.Percent() < 20.Percent()}");
Console.WriteLine($"10% + 15% = {10.Percent() + 15.Percent()}");

// Values over 100% are fine for growth, but not for a discount.
Console.WriteLine($"{price} increased by 150% = {price.IncreaseBy(150.Percent()):0.##}");

try
{
    price.DecreaseBy(150.Percent());
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"Rejected: {ex.ParamName} is {ex.ActualValue}.");
}
