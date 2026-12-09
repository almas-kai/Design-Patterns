namespace Flyweight;

///<summary>
///  Flyweight: the intrinsic state (name, color, texture) that many trees have in common.
///  It is immutable, because it is shared. Anything that differs per tree is passed in as a parameter.
///</summary>
public sealed record TreeType(string Name, string Color, string Texture)
{
    public void Draw(int x, int y)
    {
        Console.WriteLine($"Drawing a {Color} {Name} ({Texture}) at ({x}, {y}).");
    }
}
