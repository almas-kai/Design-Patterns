namespace Bridge;

///<summary>
///  Implementor: the weapon-specific part, independent of any character type.
///</summary>
interface IWeapon
{
    string Name { get; }
    int Damage { get; }
    string Use();
}
