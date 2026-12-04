namespace Composite;

///<summary>
///  Leaf: a simple element that has no children and does the real work itself.
///  Named <c>FileNode</c> to avoid clashing with <see cref="System.IO.File"/>.
///</summary>
class FileNode(string name, int size) : IFileSystemItem
{
    public string Name { get; } = name;
    public int Size { get; } = size;

    public void Delete()
    {
        Console.WriteLine($"Deleted file \"{Name}\".");
    }

    public void Display(int depth = 0)
    {
        Console.WriteLine($"{new string(' ', depth * 2)}- {Name} ({Size})");
    }
}
