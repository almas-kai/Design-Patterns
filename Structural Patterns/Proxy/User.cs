namespace Proxy;

///<summary>
///  A user. Immutable, so a proxy can safely keep and share instances.
///</summary>
public sealed class User
{
    public User(string name, int age)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentOutOfRangeException.ThrowIfNegative(age);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(age, 120);

        Name = name;
        Age = age;
    }

    public string Name { get; }

    public int Age { get; }

    public override string ToString() => $"{Name} ({Age})";
}
