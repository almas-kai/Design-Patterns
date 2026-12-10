using PropertyProxy;

var creature = new Creature();
creature.Agility.Changed += (oldValue, newValue) => Console.WriteLine($"Agility: {oldValue} -> {newValue}");

creature.Agility.Value = 12;
creature.Agility.Value = 12; // same value, no notification

// The proxy converts to the plain value when it is read.
int total = creature.Agility + creature.Strength;
Console.WriteLine($"Agility + Strength = {total}");

// A property is an object, so it can be passed to code that doesn't know which property it is.
Boost(creature.Agility, 5);
Boost(creature.Strength, 3);

try
{
    Boost(creature.Agility, 10); // 17 + 10 = 27, outside 1..20
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Rejected: {ex.Message} Agility is still {creature.Agility}.");
}

static void Boost(Property<int> stat, int amount) => stat.Value += amount;
