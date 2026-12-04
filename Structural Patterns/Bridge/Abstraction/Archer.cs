namespace Bridge;

///<summary>
///  Refined abstraction: archers get a 1.5x damage bonus on top of the weapon's damage.
///</summary>
class Archer : Character
{
    public Archer(IWeapon weapon) : base(weapon) { }

    public override void Attack()
    {
        Console.WriteLine($"The archer is {_weapon.Use()} ({_weapon.Name}) for {_weapon.Damage * 1.5:F1} damage.");
    }
}
