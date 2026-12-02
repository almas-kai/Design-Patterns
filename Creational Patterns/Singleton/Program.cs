namespace Singleton;

class Program
{
    static void Main(string[] args)
    {
        SimpleSingleton simple1 = SimpleSingleton.Instance;
        SimpleSingleton simple2 = SimpleSingleton.Instance;
        Console.WriteLine($"Simple: {simple1.Uniqueness}, same instance: {ReferenceEquals(simple1, simple2)}");

        ModernSingleton modern1 = ModernSingleton.Instance;
        ModernSingleton modern2 = ModernSingleton.Instance;
        Console.WriteLine($"Modern: {modern1.UniqueField}, same instance: {ReferenceEquals(modern1, modern2)}");

        // Request the thread-safe singleton from many threads at once: there must be exactly one distinct instance.
        ThreadSafeSingleton[] instances = new ThreadSafeSingleton[1000];
        Parallel.For(0, instances.Length, i => instances[i] = ThreadSafeSingleton.Instance);
        int distinct = instances.Distinct().Count();
        Console.WriteLine($"ThreadSafe: {ThreadSafeSingleton.Instance.Uniqueness}, distinct instances from 1000 parallel requests: {distinct}");
    }
}
