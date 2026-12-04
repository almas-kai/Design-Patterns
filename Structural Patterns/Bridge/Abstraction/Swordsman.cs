namespace Bridge;

///<summary>
///  Refined abstraction: swordsmen add a flat +5 strength bonus to the weapon's damage.
///</summary>
class Swordsman : Character
{
    public Swordsman(IWeapon weapon) : base(weapon) { }

    public override void Attack()
    {
        Console.WriteLine($"The swordsman is {_weapon.Use()} ({_weapon.Name}) for {_weapon.Damage + 5} damage.");
    }
}
