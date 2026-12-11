using Command;
using Command.Commands;

// The client creates the receiver, the commands and the invoker, and decides what runs when.
var robot = new Robot("Super Bot");
var controller = new RobotController();

Console.WriteLine($"Start:          {robot}");

controller.Run(new MoveCommand(robot, 3));
Console.WriteLine($"Move 3:         {robot}");

controller.Run(new TurnCommand(robot, Turn.Right));
Console.WriteLine($"Turn right:     {robot}");

// Commands are objects, so they can wait in a queue and run later.
var plan = new Queue<ICommand>([new MoveCommand(robot, 2), new TurnCommand(robot, Turn.Left)]);
Console.WriteLine($"Planned {plan.Count} commands, robot has not moved: {robot}");

while (plan.Count > 0)
    controller.Run(plan.Dequeue());
Console.WriteLine($"Plan done:      {robot}");

// A macro is a command made of commands, and it is undone in one step.
controller.Run(new MacroCommand(
    new MoveCommand(robot, 1),
    new TurnCommand(robot, Turn.Right),
    new MoveCommand(robot, 1)));
Console.WriteLine($"Macro:          {robot}");

controller.Undo();
Console.WriteLine($"Undo macro:     {robot}");

controller.Undo();
Console.WriteLine($"Undo:           {robot}");

controller.Redo();
Console.WriteLine($"Redo:           {robot}");

// A new command ends the redo line.
controller.Run(new MoveCommand(robot, 5));
Console.WriteLine($"Move 5:         {robot}");
Console.WriteLine($"Redo possible:  {controller.Redo()}");

while (controller.Undo()) { }
Console.WriteLine($"Undo all:       {robot}");
