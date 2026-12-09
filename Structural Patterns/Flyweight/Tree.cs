namespace Flyweight;

///<summary>
///  Context: holds the extrinsic state (the position) and a reference to the shared flyweight.
///  The object is small, so there can be a huge number of them.
///</summary>
public sealed class Tree(int x, int y, TreeType type)
{
    public TreeType Type { get; } = type;

    public void Draw()
    {
        Type.Draw(x, y);
    }
}
