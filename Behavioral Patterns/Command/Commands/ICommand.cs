namespace Command.Commands;

/// <summary>
/// A request turned into an object. It can be stored, queued, run later and undone.
/// </summary>
internal interface ICommand
{
    void Execute();
    void Undo();
}
