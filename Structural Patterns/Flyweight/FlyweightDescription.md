# Flyweight Design Pattern

Flyweight saves memory when a program needs a huge number of similar objects. The state that many objects have in common is moved into a few shared, immutable objects (flyweights), and each object keeps only what is unique to it plus a reference to the shared one.

Example: a forest of 10,000 trees. Every tree has a position, but only a few kinds of trees exist (name, color, texture). `TreeType` holds the shared data and is created once per kind, `Tree` holds just its position and a reference to its `TreeType`. See `Program.cs`: 10,000 trees, 3 tree types.

## The problem it solves

Creating many objects that each carry the same heavy data (textures, strings, configuration) uses far more memory than needed. Splitting the state in two removes the duplication:

* **Intrinsic state**: the same for many objects, independent of the context. It lives in the flyweight and is shared (`TreeType`).
* **Extrinsic state**: unique for each object or depends on the context. It is stored outside the flyweight, or passed to its methods as parameters (the `x` and `y` of a tree).

## Roles

* **Flyweight** (`TreeType`): the shared object with the intrinsic state. It must be immutable.
* **Flyweight factory** (`TreeTypeFactory`): keeps the existing flyweights and returns the right one, creating it only when it doesn't exist yet.
* **Context** (`Tree`): the lightweight object with the extrinsic state and a reference to a flyweight.
* **Client** (`Forest`): gets flyweights only from the factory and manages the contexts.

## Implementation steps

1. Check that the problem is real: a very large number of objects, a noticeable amount of duplicated data, and a measured memory cost.
2. Split the fields of the class into intrinsic (shared) and extrinsic (unique).
3. Keep the intrinsic fields in the flyweight class and make it immutable (set them only in the constructor).
4. Pass the extrinsic state to the flyweight's methods, or keep it in the context object.
5. Create a factory with a dictionary keyed by the intrinsic state. Make it thread-safe if it can be used from several threads.
6. Make clients get flyweights only from the factory.

## Pros

* Much less memory when there are many objects with repeated data.
* Equal state is stored once, so the flyweights can also be compared by reference.

## Cons

* Trades memory for CPU: every lookup costs time, and the extrinsic state may need to be recalculated or passed around.
* The code gets more complicated, because the state of one object is split between two classes.
* Flyweights must be immutable. Changing a shared object changes it for every object that uses it.
* It does not help when there are few objects, or when most of the state is unique.
* A factory that caches forever keeps flyweights alive. It may need a cleanup policy.

## In .NET

* `string.Intern` and string literals: equal strings are stored once and shared by reference.
* `Array.Empty<T>()` returns one shared empty array for each `T`.
* `Task.CompletedTask` is one shared completed task, instead of creating a new one on every call.

## Compared with other patterns

* **Singleton**: one instance of a class for the whole program. A flyweight factory holds one instance per distinct state, and the class has many instances.
* **Object Pool**: objects are borrowed, changed, and returned, and are meant to be reused for expensive resources (connections, buffers). Flyweights are never returned, they are immutable and shared by many users at the same time.
* **Prototype**: creates new objects by copying. Flyweight avoids creating copies by sharing.
* **Composite**: the leaves of a large tree structure are good candidates for flyweights, to save memory.
* **Factory**: the flyweight factory is a factory with a cache.
* **Value types**: a small immutable `struct` can be cheaper than a shared object when the intrinsic data is tiny.

## JavaScript

* A `Map` keyed by a string made from the intrinsic values is the usual cache. A `WeakRef` or a `FinalizationRegistry` lets unused flyweights be collected, which fits a factory that would otherwise keep everything forever.
* Strings and small numbers are primitives, and the engine already shares them, so there is no need to build flyweights for them.
* `Object.freeze` helps to keep a shared object immutable.

## TypeScript

* `readonly` fields and `Readonly<T>` make the flyweight's immutability a compile-time rule.
