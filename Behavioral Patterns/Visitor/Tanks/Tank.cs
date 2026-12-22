namespace Visitor;

///<summary>
///  The element base class. Accept lets a visitor in. Each concrete tank implements it by calling the Visit overload for its own type.
///</summary>
internal abstract class Tank(int health)
{
    public int Health { get; private set; } = health;

    public bool IsDestroyed => Health == 0;

    public void TakeDamage(int damage)
    {
        Health = Math.Max(0, Health - damage);
    }

    public abstract void Accept(IVisitor visitor);
}
