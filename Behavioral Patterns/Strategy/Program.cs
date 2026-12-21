using Strategy;

var cart = new ShoppingCart(1000m);

Console.WriteLine($"1. No discount: {cart.GetTotal()}");

cart.SetDiscount(new PercentageDiscount(50));
Console.WriteLine($"2. 50% off: {cart.GetTotal()}");

cart.SetDiscount(new FixedAmountDiscount(100));
Console.WriteLine($"3. 100 off: {cart.GetTotal()}");

cart.SetDiscount(new FixedAmountDiscount(5000));
Console.WriteLine($"4. 5000 off (never below zero): {cart.GetTotal()}");
