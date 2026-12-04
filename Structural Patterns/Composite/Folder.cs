namespace Composite;

///<summary>
///  Composite: a container that stores any <see cref="IFileSystemItem"/> (files or other folders)
///  and delegates the work to them. This is what makes the tree recursive.
///  The child management methods live here and not in the interface (the "safe" variant of the pattern),
///  so a file can't be asked to add children.
///</summary>
class Folder(string name) : IFileSystemItem
{
    private const int Overhead = 4;
    private readonly List<IFileSystemItem> _children = [];

    public string Name { get; } = name;

    public int Size => Overhead + _children.Sum(child => child.Size);

    public void Add(IFileSystemItem child)
    {
        _children.Add(child);
    }

    public void Remove(IFileSystemItem child)
    {
        _children.Remove(child);
    }

    public void Delete()
    {
        foreach (IFileSystemItem child in _children)
        {
            child.Delete();
        }
        _children.Clear();
        Console.WriteLine($"Deleted folder \"{Name}\".");
    }

    public void Display(int depth = 0)
    {
        Console.WriteLine($"{new string(' ', depth * 2)}+ {Name} ({Size})");
        foreach (IFileSystemItem child in _children)
        {
            child.Display(depth + 1);
        }
    }
}
