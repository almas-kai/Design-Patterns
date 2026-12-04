namespace Bridge;

class Sword : IWeapon
{
    public string Name => "Sword";
    public int Damage => 10;
    public string Use() => "swinging the sword";
}
