namespace Memento;

///<summary>
///  The caretaker. It stores the mementos and hands them back, but it can't look inside them.
///</summary>
internal sealed class History(TextEditor editor)
{
    private readonly Stack<IMemento> _mementos = new();

    public void Save(string name)
    {
        _mementos.Push(editor.Save(name));
    }

    public IMemento? Undo()
    {
        if (!_mementos.TryPop(out IMemento? memento))
        {
            return null;
        }

        editor.Restore(memento);
        return memento;
    }
}
