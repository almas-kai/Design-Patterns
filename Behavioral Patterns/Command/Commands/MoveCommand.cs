namespace Command.Commands;

/// <summary>
/// The distance is the data stored in the command. Undo moves the opposite way.
/// </summary>
internal sealed class MoveCommand(Robot robot, int distance) : ICommand
{
    public void Execute() => robot.Move(distance);

    public void Undo() => robot.Move(-distance);
}
