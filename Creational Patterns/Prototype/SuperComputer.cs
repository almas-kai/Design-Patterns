namespace Prototype;

///<summary>
///  The class that utilizes the Prototype pattern.
///</summary>
public class SuperComputer : IPrototype<SuperComputer>
{
    public int MeaningOfLife { get; private set; }

    public SuperComputer Clone()
    {
        // A shallow copy is enough here, because the only field is a value type.
        return (SuperComputer)MemberwiseClone();
    }

    public void FindMeaningOfLife()
    {
        Console.WriteLine("Calculating ...");
        // Simulate heavy computation.
        Thread.Sleep(3000);

        MeaningOfLife = 42;
    }
}
