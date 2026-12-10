namespace CompositeProxy;

///<summary>
///  Composite proxy: stands in for one particle, but owns no data. It holds the container and an index,
///  and every property reads or writes the matching slot in one of the container's arrays.
///  The caller writes <c>particles[5].X += 1</c> as if particles were objects, while the data stays in a structure of arrays.
///  It is a struct, so creating a handle does not allocate.
///</summary>
public readonly struct Particle
{
    private readonly Particles _owner;
    private readonly int _index;

    internal Particle(Particles owner, int index)
    {
        _owner = owner;
        _index = index;
    }

    public int Index => _index;

    public float X
    {
        get => _owner.X[_index];
        set => _owner.X[_index] = value;
    }

    public float Y
    {
        get => _owner.Y[_index];
        set => _owner.Y[_index] = value;
    }

    public float VelocityX
    {
        get => _owner.VelocityX[_index];
        set => _owner.VelocityX[_index] = value;
    }

    public float VelocityY
    {
        get => _owner.VelocityY[_index];
        set => _owner.VelocityY[_index] = value;
    }

    public override string ToString() => $"#{_index} at ({X}, {Y}) moving ({VelocityX}, {VelocityY})";
}
