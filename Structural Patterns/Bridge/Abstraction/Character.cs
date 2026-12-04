namespace Bridge;

///<summary>
///  Abstraction: holds a reference (the "bridge") to an <see cref="IWeapon"/> and delegates the weapon-specific work to it.
///</summary>
abstract class Character
{
    private protected IWeapon _weapon;

    protected Character(IWeapon weapon)
    {
        _weapon = weapon;
    }

    ///<summary>
    ///  Swaps the implementation at run-time.
    ///</summary>
    public void Equip(IWeapon weapon)
    {
        _weapon = weapon;
    }

    public abstract void Attack();
}
