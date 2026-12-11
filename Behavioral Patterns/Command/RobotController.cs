using Command.Commands;

namespace Command;

/// <summary>
/// The invoker. It runs commands and keeps the history for undo and redo.
/// It knows only the <see cref="ICommand"/> interface, not the concrete commands or the robot.
/// </summary>
internal sealed class RobotController
{
    private readonly Stack<ICommand> _done = new();
    private readonly Stack<ICommand> _undone = new();

    public void Run(ICommand command)
    {
        // Run first, so a command that throws never gets into the history.
        command.Execute();
        _done.Push(command);

        // A new command ends the redo line.
        _undone.Clear();
    }

    public bool Undo()
    {
        if (!_done.TryPop(out var command))
            return false;

        command.Undo();
        _undone.Push(command);
        return true;
    }

    public bool Redo()
    {
        if (!_undone.TryPop(out var command))
            return false;

        command.Execute();
        _done.Push(command);
        return true;
    }
}
