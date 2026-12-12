using Memento;

var editor = new TextEditor();
var history = new History(editor);

Console.WriteLine("1. Save before each change, then edit:");
history.Save("empty");
editor.Type("Hello");
Console.WriteLine(editor);

history.Save("Hello");
editor.Type(" world");
Console.WriteLine(editor);

history.Save("Hello world");
editor.MoveCursor(0);
editor.Type(">> ");
Console.WriteLine(editor);

Console.WriteLine("\n2. Undo restores the text and the cursor:");
IMemento? memento;
while ((memento = history.Undo()) is not null)
{
    Console.WriteLine($"Undo to \"{memento.Name}\": {editor}");
}

Console.WriteLine("Nothing left to undo.");
