# Decorator Design Pattern

Decorator adds behavior to an object by wrapping it in another object with the same interface. Wrappers can be stacked, added and removed at runtime, and the wrapped object and its other users don't change. It is also called Wrapper.

Example: `ConsolePrinter` prints plain text. `BoldDecorator`, `ItalicDecorator` and `PrefixDecorator` wrap any `IPrinter` and change the message before passing it on, so `new ItalicDecorator(new BoldDecorator(new ConsolePrinter()))` prints bold italic text.

## The problem it solves

Extending behavior with inheritance is static and combinatorial. Bold, italic, and prefixed printers in every combination would need a subclass for each: `BoldPrinter`, `ItalicPrinter`, `BoldItalicPrinter`, `PrefixedBoldPrinter`, ... Decorator uses composition instead: each feature is one small class, and combinations are built at runtime.

## Roles

* **Component** (`IPrinter`): the interface shared by the real object and the wrappers.
* **Concrete Component** (`ConsolePrinter`): the object that does the real work.
* **Base Decorator** (`PrinterDecorator`): implements the component interface, holds a reference to another component, and forwards calls to it.
* **Concrete Decorators** (`BoldDecorator`, `ItalicDecorator`, `PrefixDecorator`): add behavior before or after (or instead of) forwarding the call.
* **Client**: builds the chain, in the order it needs.

## Implementation steps

1. Make sure the primary object has a clear interface, and extract it if needed.
2. Create the base decorator that implements the interface and wraps another instance of it.
3. Create concrete decorators that override the methods they care about and call the base for the rest.
4. Let the client create the decorators and compose them.

## Order matters

The outermost decorator runs first, and each inner one sees the result. `Prefix(Bold(printer))` adds the prefix and then bolds everything, so the prefix is bold. `Bold(Prefix(printer))` makes the message bold first and then adds the prefix, so the prefix is not bold. See `Program.cs`.

## Pros

* Adds behavior without changing existing classes (OCP).
* Each decorator has one job (SRP), and features can be combined freely.
* Behavior can be added and removed at runtime.
* A flexible alternative to subclassing, and it also works with sealed classes.

## Cons

* Many small classes, and long chains are hard to read and debug.
* The result depends on the order of wrappers (see above).
* It is hard to remove one specific wrapper from the middle of a chain.
* Every layer adds an extra call.
* The decorator is not the same object as the original, so identity checks and type checks (`is`, `as`) see the wrapper.

## In .NET

Streams are the classic example: `new GZipStream(new BufferedStream(new FileStream(...)), ...)` wraps a stream in other streams that add buffering and compression. ASP.NET Core `DelegatingHandler` for `HttpClient` works in a similar way.

## Compared with other patterns

* **Proxy**: the same structure, but a proxy controls access to its object (lazy loading, caching, security) and usually creates or manages it itself. A decorator adds responsibilities and is composed by the client.
* **Adapter**: changes the interface of an object. A decorator keeps the interface the same.
* **Composite**: a decorator is like a composite with one child, but it adds behavior instead of aggregating results.
* **Chain of Responsibility**: similar chain structure, but a handler may stop the chain. A decorator always passes the call on (usually).
* **Strategy**: a strategy replaces the guts of an object, a decorator wraps its outside.

## JavaScript

* The idiomatic form is a higher-order function that takes a function and returns a wrapped one with extra behavior. Wrappers stack by calling one on the result of another.
* Express and Koa middleware work on the same idea: each layer wraps the next one.
* Decorator syntax (`@decorator`, supported by TypeScript 5 and a TC39 proposal) is a language feature that helps apply this, but it is not the pattern itself.

## TypeScript

* A generic wrapper such as `<A extends unknown[], R>(fn: (...args: A) => R) => (...args: A) => R` keeps the exact signature of the decorated function.
* TypeScript 5 supports the standard decorator syntax for classes and methods. The older `experimentalDecorators` option is a different, legacy implementation.
