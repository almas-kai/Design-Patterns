using System.Diagnostics;

namespace Prototype;

class Program
{
    static void Main(string[] args)
    {
        Stopwatch stopwatch = Stopwatch.StartNew();
        SuperComputer sp = new SuperComputer();
        sp.FindMeaningOfLife();
        Console.WriteLine($"Original: {sp.MeaningOfLife} ({stopwatch.ElapsedMilliseconds} ms)");

        stopwatch.Restart();
        SuperComputer clone = sp.Clone();
        Console.WriteLine($"Clone: {clone.MeaningOfLife} ({stopwatch.ElapsedMilliseconds} ms)");

        Console.WriteLine($"Same instance: {ReferenceEquals(clone, sp)}");
    }
}
