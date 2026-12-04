namespace Bridge;

class Bow : IWeapon
{
    public string Name => "Bow";
    public int Damage => 8;
    public string Use() => "shooting an arrow";
}
