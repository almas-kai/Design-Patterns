using System.Diagnostics;
using CompositeProxy;

const int count = 2_000_000;

// The client uses handles as if they were objects.
var particles = new Particles(count);
var first = particles[0];
first.X = 10;
first.VelocityX = 2;
first.VelocityY = -1;
first.X += 1;

Console.WriteLine(particles[0]);
Console.WriteLine($"The handle wrote into the shared array: {particles.X[0]}");

// Fill both layouts with the same data through their own API.
var objects = new ParticleObject[count];
for (var i = 0; i < count; i++)
{
    var particle = particles[i]; // a local variable, because a setter cannot be called on a returned struct
    particle.X = i;
    particle.VelocityX = 1;
    particle.VelocityY = 0.5f;

    objects[i] = new ParticleObject { X = i, VelocityX = 1, VelocityY = 0.5f };
}

// Same work, two layouts. The numbers depend on the machine, but the structure of arrays is usually faster here.
Measure("Array of structures", () => ParticleObject.Advance(objects, 0.016f));
Measure("Structure of arrays", () => particles.Advance(0.016f));

Console.WriteLine($"Same result: {objects[1000].X == particles[1000].X}");

static void Measure(string name, Action work)
{
    work(); // warm up, so the JIT is not part of the measurement
    var watch = Stopwatch.StartNew();
    for (var i = 0; i < 20; i++)
    {
        work();
    }

    watch.Stop();
    Console.WriteLine($"{name}: {watch.ElapsedMilliseconds} ms");
}
