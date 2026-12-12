namespace Memento;

///<summary>
///  The narrow interface of a memento. The caretaker sees only this (a name), never the saved state.
///</summary>
internal interface IMemento
{
    string Name { get; }
}
