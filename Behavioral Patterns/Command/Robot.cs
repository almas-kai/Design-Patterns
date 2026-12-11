namespace Command;

internal enum Heading { North, East, South, West }

/// <summary>
/// The receiver. It does the real work and knows nothing about commands.
/// </summary>
internal sealed class Robot(string name)
{
    public int X { get; private set; }
    public int Y { get; private set; }
    public Heading Heading { get; private set; } = Heading.North;

    /// <summary>Moves along the current heading. A negative distance moves backwards.</summary>
    public void Move(int distance)
    {
        switch (Heading)
        {
            case Heading.North: Y += distance; break;
            case Heading.East: X += distance; break;
            case Heading.South: Y -= distance; break;
            case Heading.West: X -= distance; break;
        }
    }

    public void TurnRight() => Heading = (Heading)(((int)Heading + 1) % 4);

    public void TurnLeft() => Heading = (Heading)(((int)Heading + 3) % 4);

    public override string ToString() => $"{name} at ({X}, {Y}) facing {Heading}";
}
