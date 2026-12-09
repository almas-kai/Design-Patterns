using Flyweight;

var factory = new TreeTypeFactory();
var forest = new Forest(factory);

(string Name, string Color, string Texture)[] kinds =
[
    ("Oak", "green", "oak-bark.png"),
    ("Pine", "dark green", "pine-bark.png"),
    ("Birch", "light green", "birch-bark.png")
];

var random = new Random(42);
const int treeCount = 10_000;

for (int i = 0; i < treeCount; i++)
{
    var kind = kinds[random.Next(kinds.Length)];
    forest.PlantTree(random.Next(1000), random.Next(1000), kind.Name, kind.Color, kind.Texture);
}

Console.WriteLine($"Trees: {forest.Trees.Count}, tree types: {factory.Count}.");
Console.WriteLine();

// Only the position differs. The type is the very same object.
Tree first = forest.Trees[0];
Tree other = forest.Trees.First(t => t != first && t.Type == first.Type);
Console.WriteLine($"Two trees share one type object: {ReferenceEquals(first.Type, other.Type)}.");
Console.WriteLine();

foreach (Tree tree in forest.Trees.Take(3))
{
    tree.Draw();
}
