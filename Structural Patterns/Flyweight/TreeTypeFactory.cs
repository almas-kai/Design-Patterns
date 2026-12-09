using System.Collections.Concurrent;

namespace Flyweight;

///<summary>
///  Flyweight factory: returns the existing flyweight for the given intrinsic state,
///  and creates it only when it does not exist yet. Clients never call "new TreeType" themselves.
///  The dictionary is concurrent, so two threads always get the same instance.
///</summary>
public sealed class TreeTypeFactory
{
    private readonly ConcurrentDictionary<(string Name, string Color, string Texture), TreeType> _types = new();

    public int Count => _types.Count;

    public TreeType Get(string name, string color, string texture)
    {
        return _types.GetOrAdd((name, color, texture), key => new TreeType(key.Name, key.Color, key.Texture));
    }
}
