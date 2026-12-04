namespace Composite;

///<summary>
///  Component: the common interface for both leaves (files) and composites (folders).
///  Clients work with it without caring which of the two they hold.
///</summary>
interface IFileSystemItem
{
    string Name { get; }

    ///<summary>
    ///  The size of the item. For a folder it includes everything inside it.
    ///</summary>
    int Size { get; }

    void Delete();

    ///<summary>
    ///  Prints the item, indented by its depth in the tree.
    ///</summary>
    void Display(int depth = 0);
}
