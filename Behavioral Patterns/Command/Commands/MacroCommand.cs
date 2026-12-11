namespace Command.Commands;

/// <summary>
/// A command made of other commands. To the invoker it is one command, so it is undone in one step.
/// </summary>
internal sealed class MacroCommand(params ICommand[] commands) : ICommand
{
    public void Execute()
    {
        foreach (var command in commands)
            command.Execute();
    }

    // The last step is undone first.
    public void Undo()
    {
        foreach (var command in commands.Reverse())
            command.Undo();
    }
}
