# Proxy Design Pattern

Proxy puts a stand-in object in front of another object. The stand-in has the same interface as the real one, so clients can't tell the difference, but it controls access to the real object: it can log calls, cache results, check permissions, create the object late, or forward calls to another machine.

Example: a user database. `UserDatabase` does the real work. `LoggingUserDatabase`, `CachingUserDatabase` and `ProtectedUserDatabase` all implement the same `IUserDatabase` and wrap another `IUserDatabase`, so they can be stacked in any order. See `Program.cs`: a repeated lookup reaches the real database only once, and a reader can't add users.

## The problem it solves

You need to add something around an object (access control, caching, logging, lazy creation, remote access) without changing the class and without making clients care. Putting this code into the class mixes it with the business logic. Putting it into every client duplicates it. A proxy keeps it in one place, behind the same interface.

## Roles

* **Subject** (`IUserDatabase`): the interface shared by the real object and the proxies.
* **Real subject** (`UserDatabase`): the object that does the actual work.
* **Proxy** (`LoggingUserDatabase`, `CachingUserDatabase`, `ProtectedUserDatabase`): holds a reference to a subject, implements the same interface, and decides when and how to pass the call on.
* **Client** (`Program.cs`): works with the subject interface only.

## Types of proxies

* **Remote proxy**: represents an object in another address space (another process or computer). It turns the call into a network request.
* **Virtual proxy**: creates an expensive object only when it is first needed.
* **Protection proxy**: checks access rights before the call goes through.
* **Caching proxy**: stores results and answers repeated requests itself.
* **Logging proxy**: records calls, results, and failures.
* **Smart reference**: tracks the use of the object, for example to release it when nobody uses it any more.
* **Property proxy**: stands in for a single value instead of a whole object, to add validation or change notification. It has its own example and description in `../PropertyProxy`.
* **Value proxy**: stands in for a plain number and gives it a meaning and its own behavior (`Percentage` instead of `decimal`). It has its own example and description in `../ValueProxy`.
* **Composite proxy**: stands in for one object whose fields are stored in shared arrays (structure of arrays), to keep an object-style API over a fast layout. It has its own example and description in `../CompositeProxy`.

## Implementation steps

1. Define the subject interface, or extract it from the real class.
2. Create the proxy class that implements it and receives a subject in the constructor (the interface, not the concrete class, so proxies can be stacked and replaced in tests).
3. Put the extra behavior before or after the call to the wrapped subject. Pass the call on exactly as it came, and let exceptions through unless the proxy has a reason to handle them.
4. Let the client, or a factory or the DI container, build the chain. Clients should never know which one they got.

## Pros

* The real class stays unchanged and focused on its own job (open/closed principle).
* Works even when the real object is not ready, not available, or not yours.
* Cross-cutting concerns live in one place and can be combined.

## Cons

* More classes. A hand-written proxy repeats every member of the interface.
* An extra layer adds a little time to every call, and a lazy or remote proxy can make a fast call slow without the client noticing.
* A proxy can change the original behavior (stale cache, rejected call), so it has to stay faithful to the contract of the subject.

## In .NET

* `DispatchProxy` creates a proxy for an interface at runtime, so the forwarding code is written once. Libraries such as Castle DynamicProxy do the same for classes.
* `Lazy<T>` is a virtual proxy in spirit: the object is created on first use.
* Entity Framework lazy-loading proxies are subclasses generated at runtime, which load related data on first access.
* Generated clients (gRPC, WCF, `HttpClient`-based typed clients) are remote proxies.
* `IMemoryCache` and decorating a service in the DI container are the usual ways to build caching proxies.

## Compared with other patterns

* **Decorator**: has the same structure, but a different goal. A decorator adds new behavior, and the client usually builds the stack on purpose. A proxy controls access to the object, and it often manages the lifetime of the real object itself.
* **Adapter**: gives an object a different interface. A proxy keeps the same one.
* **Facade**: gives a simpler interface to a whole subsystem. A proxy stands in for one object and keeps its interface.
* **Flyweight**: shares objects to save memory. A virtual proxy delays creating one object.

## JavaScript

* The built-in `Proxy` object wraps any object and intercepts operations such as `get`, `set`, `has`, and `deleteProperty` in handler functions. No interface or hand-written forwarding is needed.
* It is how frameworks implement reactivity (Vue 3 tracks reads and writes through it), validation, and read-only views.
* Caveats: it is slower than a direct access, and a proxy is not equal to its target (`proxy !== target`). Objects with internal slots (`Map`, `Date`) need their methods bound to the target.
* `Reflect` calls inside the handler forward the operation correctly.

## TypeScript

* Types are not checked inside the handler, so `new Proxy<T>(target, handler)` returns the same type `T` as the target. The compiler can't verify what the handler does with it.
* For a hand-written proxy, `implements` on the subject interface gives the same compile-time guarantee as in C#.
