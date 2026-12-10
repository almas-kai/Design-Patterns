namespace CompositeProxy;

///<summary>
///  The storage: a structure of arrays (SoA). Every field of every particle lives in its own array,
///  so a loop that touches only one field reads memory that is packed together.
///  Callers who want the object-style API ask for a <see cref="Particle" /> handle through the indexer.
///</summary>
public sealed class Particles
{
    internal readonly float[] X;
    internal readonly float[] Y;
    internal readonly float[] VelocityX;
    internal readonly float[] VelocityY;

    public Particles(int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);

        Count = count;
        X = new float[count];
        Y = new float[count];
        VelocityX = new float[count];
        VelocityY = new float[count];
    }

    public int Count { get; }

    ///<summary>
    ///  Returns a handle for the particle at <paramref name="index" />. No data is copied.
    ///</summary>
    public Particle this[int index]
    {
        get
        {
            ArgumentOutOfRangeException.ThrowIfNegative(index);
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, Count);

            return new Particle(this, index);
        }
    }

    ///<summary>
    ///  The bulk path: moves every particle by its velocity. It uses the arrays directly, so it skips the handles.
    ///</summary>
    public void Advance(float seconds)
    {
        for (var i = 0; i < Count; i++)
        {
            X[i] += VelocityX[i] * seconds;
        }

        for (var i = 0; i < Count; i++)
        {
            Y[i] += VelocityY[i] * seconds;
        }
    }
}
