namespace Command.Commands;

internal enum Turn { Left, Right }

internal sealed class TurnCommand(Robot robot, Turn turn) : ICommand
{
    public void Execute()
    {
        if (turn == Turn.Left) robot.TurnLeft();
        else robot.TurnRight();
    }

    public void Undo()
    {
        if (turn == Turn.Left) robot.TurnRight();
        else robot.TurnLeft();
    }
}
