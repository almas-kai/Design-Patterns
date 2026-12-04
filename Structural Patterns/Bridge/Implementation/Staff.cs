namespace Bridge;

class Staff : IWeapon
{
    public string Name => "Staff";
    public int Damage => 6;
    public string Use() => "casting a spell";
}
