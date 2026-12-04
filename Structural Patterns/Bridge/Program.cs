namespace Bridge;

class Program
{
    static void Main()
    {
        // Any character can be combined with any weapon.
        Character[] characters = [new Archer(new Bow()), new Swordsman(new Sword()), new Archer(new Sword())];
        foreach (Character character in characters)
        {
            character.Attack();
        }

        // Switching the implementation at run-time.
        Character swordsman = new Swordsman(new Sword());
        swordsman.Attack();
        swordsman.Equip(new Staff());
        swordsman.Attack();
    }
}
