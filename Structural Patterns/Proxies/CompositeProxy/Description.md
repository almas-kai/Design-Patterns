# Composite Proxy

Also known as: Handle, Struct-of-Arrays Proxy.

A composite proxy is a small handle that stands in for one object, while the data of that object is stored in several shared places, usually one array per field. The client writes `first.X += 1` as if it had a real object, and the handle forwards each read and write to the right slot. This is the Proxy pattern applied to the memory layout. "Composite proxy" is not a Gang of Four term, and it has nothing to do with the GoF Composite (a tree of parts and wholes). The name only means that one logical object is assembled from several storage places.

Example: particles. `Particles` stores `X`, `Y`, `VelocityX`, and `VelocityY` in four arrays (a structure of arrays, SoA). `Particle` is the handle: an index and a reference to `Particles`, with an `X` property that reads `X[index]`. See `Program.cs`: the handle changes the shared array, and a bulk `Advance` over the arrays is compared with the same work over an array of `ParticleObject` (an array of structures, AoS).

## The problem it solves

The natural model is an array of structures: one object per particle, with all its fields side by side. A loop that touches only `X` still pulls `Y` and the velocities into the CPU cache, which wastes memory bandwidth and blocks vectorization. A structure of arrays packs each field together, and the same loop gets much faster. The cost is the code: `xs[i]`, `ys[i]`, and `vxs[i]` are easy to mix up, and there is no object to pass around. A composite proxy keeps the SoA storage and still gives callers an object-style API.

## When to use it

Use it when all of these are true:

* You have a very large number of items (thousands to millions).
* A hot loop touches only one or a few fields of each item.
* You have measured, and the memory layout is the bottleneck.

Skip it when:

* The collection is small, or the loops use most fields of each item anyway. Then AoS is as fast and simpler.
* The code is not performance-critical. The handle adds an indirection on every access, and the layout is harder to read.
* Items are added, removed, or reordered often. The arrays have to be kept in step.

## Roles

* **Storage** (`Particles`): owns the arrays, creates handles through its indexer, and offers bulk operations that use the arrays directly (`Advance`).
* **Composite proxy** (`Particle`): holds the storage and an index, owns no data, and maps each property to a slot in one array.
* **Baseline** (`ParticleObject`): the array-of-structures version, for comparison.
* **Client** (`Program.cs`): uses handles for single items and bulk methods for loops.

## Implementation steps

1. Put every field in its own array in one storage class, all with the same length.
2. Create a handle type with the storage and an index. Make it a `readonly struct`, so creating one does not allocate.
3. Give the handle one property per field. Each getter and setter reads or writes `array[index]`.
4. Give the storage an indexer that returns a handle, and check the index there.
5. Write the hot loops as methods of the storage over the raw arrays, and keep the handle for convenience.

## Pitfalls

* **Setters on a returned struct.** `particles[0].X = 1` does not compile, because the indexer returns a copy. Store the handle in a local first (`var particle = particles[0]; particle.X = 1;`). A class handle avoids this but allocates.
* **A handle is only an index.** If items are removed or swapped, an old handle points to a different item. Do not keep handles across changes.
* **Do not loop through handles.** `for each i: particles[i].X += ...` brings back the indirection you wanted to remove. Bulk work belongs on the arrays.
* **Keep the arrays in step.** Adding a field means adding an array, a property, and the resize logic.
* **Measure.** The speed-up depends on the access pattern and the machine. In `Program.cs` the SoA loop was about three times faster on one machine, but the numbers will differ on yours.

## Pros

* Bulk loops over one field are cache-friendly and can be vectorized.
* The client still sees an object-style API, so the layout can change without touching client code.
* The handle is a small struct and creates no garbage.

## Cons

* More code than a list of objects: one array, one property, and one resize rule per field.
* Handles are fragile when items move.
* Every access through a handle costs an index lookup and a bounds check.
* Tools that expect plain objects (serializers, ORMs, data binding, debuggers) see the arrays, not the particles.

## In .NET

* `Span<T>` and `Memory<T>` give safe, fast views of the arrays, and `System.Numerics.Vector<T>` or `System.Runtime.Intrinsics` process many elements per instruction on SoA data.
* `struct` arrays (`Particle[]`) are already contiguous, but they are AoS. They help with allocations, not with field-wise loops.
* Game engines call this idea data-oriented design, and entity component systems (such as Unity DOTS) store each component type in its own array.
* `ref` returns (`ref float X(int index)`) can replace the setter, so `particles.X(5) += 1` compiles without a local variable.

## Compared with other patterns

* **Property proxy**: controls one value of a mutable slot (validation, `Changed`). A composite proxy controls where the fields of one object live.
* **Value proxy**: gives a plain number its own type and meaning. A composite proxy has no meaning of its own, it forwards to storage.
* **Proxy**: the classic one shares an interface with a real object. A composite proxy has no real object behind it, only slots in shared arrays.
* **Flyweight**: shares data between objects to save memory. A composite proxy keeps each item's data separate but stores it in a different layout, to be faster.
* **Composite (GoF)**: a tree of nodes that are treated alike. Unrelated, apart from the word.

## JavaScript

* The storage is typed arrays (`Float32Array`), which are contiguous and fast. Regular arrays of objects are AoS.
* The handle is a small class with getters and setters over an index, or a built-in `Proxy` with a `get` and `set` trap.
* Handles are heap objects, so creating millions of them in a loop gives the garbage collector work. Loop over the typed arrays instead.
* `SharedArrayBuffer` lets workers share the same arrays.

## TypeScript

* Typed arrays have their own types (`Float32Array`), so the storage class can be fully typed.
* The handle can be an interface with `x: number` and `y: number`, implemented by the class with accessors, so the client depends only on the interface.
