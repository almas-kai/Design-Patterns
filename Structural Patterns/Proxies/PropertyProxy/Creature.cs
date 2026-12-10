namespace PropertyProxy;

///<summary>
///  A game creature. Its stats are property proxies, all with the same rule (1 to 20),
///  so the rule is written once. The members are get-only, so the proxies can't be replaced.
///</summary>
public sealed class Creature
{
    public Property<int> Agility { get; } = new(10, IsValidStat);

    public Property<int> Strength { get; } = new(10, IsValidStat);

    private static bool IsValidStat(int value) => value is >= 1 and <= 20;
}
