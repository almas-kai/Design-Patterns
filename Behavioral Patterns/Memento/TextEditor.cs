namespace Memento;

///<summary>
///  The originator. It owns the state, and it is the only class that can create a memento and read it back.
///</summary>
internal sealed class TextEditor
{
    public string Text { get; private set; } = string.Empty;
    public int Cursor { get; private set; }

    public void Type(string text)
    {
        Text = Text.Insert(Cursor, text);
        Cursor += text.Length;
    }

    public void MoveCursor(int position)
    {
        Cursor = Math.Clamp(position, 0, Text.Length);
    }

    public IMemento Save(string name)
    {
        return new Snapshot(name, Text, Cursor);
    }

    public void Restore(IMemento memento)
    {
        if (memento is not Snapshot snapshot)
        {
            throw new ArgumentException("The memento was not created by a TextEditor.", nameof(memento));
        }

        Text = snapshot.Text;
        Cursor = snapshot.Cursor;
    }

    // The cursor is shown as a bar.
    public override string ToString()
    {
        return Text.Insert(Cursor, "|");
    }

    ///<summary>
    ///  The memento. It is private, so nobody outside the editor can see or change the saved state.
    ///</summary>
    private sealed record Snapshot(string Name, string Text, int Cursor) : IMemento;
}
