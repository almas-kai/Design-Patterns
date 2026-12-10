namespace CompositeProxy;

///<summary>
///  The baseline: an array of structures (AoS). Each particle is one object with all of its fields side by side.
///  It is the simplest design, and it is the one the composite proxy is compared with.
///</summary>
public sealed class ParticleObject
{
    public float X;
    public float Y;
    public float VelocityX;
    public float VelocityY;

    public static void Advance(ParticleObject[] particles, float seconds)
    {
        foreach (var particle in particles)
        {
            particle.X += particle.VelocityX * seconds;
        }

        foreach (var particle in particles)
        {
            particle.Y += particle.VelocityY * seconds;
        }
    }
}
