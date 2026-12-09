namespace Flyweight;

///<summary>
///  Client: plants trees and gets their types from the factory, so equal types are shared.
///</summary>
public sealed class Forest(TreeTypeFactory factory)
{
    private readonly List<Tree> _trees = [];

    public IReadOnlyList<Tree> Trees => _trees;

    public void PlantTree(int x, int y, string name, string color, string texture)
    {
        TreeType type = factory.Get(name, color, texture);
        _trees.Add(new Tree(x, y, type));
    }
}
