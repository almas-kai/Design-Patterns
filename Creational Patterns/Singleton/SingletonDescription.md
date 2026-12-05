# Singleton Pattern

The Singleton creational pattern makes sure that a class has only one instance, and gives a global point of access to it. You can use it in these cases:

* When you need to control actions across your system using one single point of access. Logging, or connection pooling are good examples of this case.
* When you need to share a resource that must be coordinated, like a file system or a network connection.
* When the class represents something that is unique by nature (e.g. application-wide configuration).

## Implementation details

Every implementation follows the same rules:

* The constructor is `private`, so clients can't create instances themselves.
* The class is `sealed`, so a subclass can't break the "only one instance" guarantee.
* A `public static` member (e.g. `Instance`) is the access point that returns the one instance.

There are three common ways to implement it:

1. **Eager initialization** (`SimpleSingleton`). A `static readonly` field creates the instance. It is thread-safe, because the runtime runs static field initializers only once. The downside is that the instance is created when the type is initialized (possibly before the first access), even if nobody uses it.
2. **Double-checked locking** (`ThreadSafeSingleton`). The instance is created lazily, on first access. The first check avoids taking the `lock` once the instance exists, the second one (inside the `lock`) prevents two threads from both creating it. The field must be `volatile`, otherwise another thread could see a partially constructed object.
3. **`Lazy<T>`** (`ModernSingleton`). Use `Lazy<T>` as the `private static readonly` field. Thread-safety is handled by this type, and the instance is created only when requested. It removes the need for `volatile`, the double `if` checks, and the `lock`. In modern C# this is the one to prefer when you need laziness.

## Drawbacks

* It violates the SRP principle, because the class has to make sure that it has only one instance and, at the same time, do its primary job.
* It's global state. Any code can reach it and change it, so dependencies are hidden: you can't see from a class's constructor that it uses the singleton.
* It's hard to unit-test, because classes are tightly coupled to the concrete singleton and can't easily get a fake in its place. State can also leak between tests.
* Reflection and serialization can create a second instance if you don't protect against it.

## Variation: Monostate (Borg)

Monostate gets the same result as Singleton (all code shares one state) without limiting the number of instances (`MonostateConfig`). Clients create objects with `new` as usual, but every object reads and writes the same `static` fields, so they behave as one.

* **Instantiation:** no private constructor and no `Instance` access point. The sharing is hidden inside the class.
* **Identity:** two Monostate objects are different references (`ReferenceEquals` is `false`), yet changing one changes the other. In a Singleton they are literally the same object.
* **Inheritance:** it can be subclassed, and the subclasses share the state too. A Singleton is usually `sealed`.
* **Drawbacks:** it is still global state (hidden dependencies, hard to test), the state is not lazy, callers can be surprised that "separate" objects affect each other, and thread safety is on you (the example uses a `lock`). It is rarely used in C#, a static class or a DI singleton usually fits better.

## Alternative: the DI container

In modern C# apps you usually don't write the pattern by hand. You register the service with a singleton lifetime in the dependency injection container (e.g. `services.AddSingleton<IMyService, MyService>()`). The container creates one instance and passes it to the classes that need it through their constructors. You get the "one instance" guarantee without global access and without the testing problems.

## JavaScript

* An ES module is evaluated once and then cached, so exporting an instance (or plain object) from a module is already a singleton. The `static instance` form is rarely needed.
* The caveat: duplicated package copies or different resolved paths produce separate module instances, and then there are two "singletons".
* Monostate is simply module-level state shared by all callers.

## TypeScript

* A `private constructor` blocks `new` in the type checker only. It does nothing at runtime, so exporting a single instance from a module is the safer approach.
* `readonly` on the exported instance or its fields protects the shared state from reassignment.
