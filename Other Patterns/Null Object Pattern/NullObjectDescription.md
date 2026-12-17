# Null Object Pattern

Also known as: Special Case (Martin Fowler's more general name for the idea).

Null Object replaces a `null` with a real object that does nothing. The object has the same interface as the others, so the client calls it like any other object and never checks for `null`. The "nothing" behaviour lives in one class, not in `if` checks all over the code.

Example: an `OrderService` writes messages to an `ILogger`. `ConsoleLogger` prints them. `NullLogger` implements the same interface and does nothing. `Program.cs` runs the same service twice, once with each logger. The service has no `if (logger != null)` anywhere, because it always gets a logger. `NullLogger` has no state, so it is a singleton (`NullLogger.Instance`).

## The problem it solves

Some collaborators are optional: a logger, a discount, a notifier, a customer who is not logged in. The easy way is to pass `null` and check it before each use. The checks spread through the code, one forgotten check is a `NullReferenceException`, and every new caller must remember the rule. With the pattern, "nothing to do" is an object, and the checks go away.

## When to use it

Use it when you notice one of these signs:

* **The same `if (x != null)` is repeated** in many places before calling the same members.
* **A missing collaborator has an obvious default behaviour,** and that default is "do nothing" or "return an empty value".
* **You want the client to treat all variants the same,** without special cases for "no one".
* **Tests or quiet modes** need a dependency that is switched off (no logging, no notifications).

Skip it when:

* The caller must know that something is missing and react (show an error, ask for input). A silent object hides this. Use `null`, an `Option`/`Maybe` type, or an exception instead.
* The "do nothing" default is not obvious or not safe. For example, a null payment gateway that "succeeds" is dangerous.
* There is only one place that checks for `null`. A single `?.` is simpler than a new class.

## Roles

* **Abstraction** (`ILogger`): the interface the client depends on.
* **Real object** (`ConsoleLogger`): does the real work.
* **Null object** (`NullLogger`): implements the interface with empty or neutral behaviour.
* **Client** (`OrderService`): uses the abstraction, and doesn't know which one it has.

## Implementation steps

1. Find the optional collaborator, and the type (an interface or a base class) the client uses to talk to it.
2. Write the null object that implements this type. Methods that return nothing are empty. Methods that return a value return a neutral one (an empty list, zero, an empty string, or another null object).
3. If the null object has no state, make it a singleton: a private constructor and a `static readonly Instance`. A variant (C# 8 and later) is a static member on the interface itself, for example `ILogger.Null`, that returns a private nested null object. No extra type is exposed. But the interface now knows one of its own implementations, and the null object is harder to see as a separate role. This example keeps the separate class.
4. Give the client the null object instead of `null`. Do it in one place (a default argument, a factory, or the DI container), not in every caller.
5. Remove the `null` checks from the client.

## Pitfalls

* **Hidden bugs.** If a real object was meant to be there, the null object hides the mistake. The program runs and does nothing. Use it only where "nothing" is a valid answer.
* **Null object that returns objects.** Return another null object or an empty collection, not `null`. Otherwise the checks come back one level deeper.
* **Mixing with `null`.** If some callers still pass `null`, you have two kinds of "nothing". Pick one rule, and turn on nullable reference types, so the compiler warns about stray `null`s.
* **Checking for the null object.** If the client starts asking `if (logger is NullLogger)`, the pattern is lost. The client should not know.
* **One null object for different interfaces.** Each abstraction needs its own null object, and this is a lot of small classes in a big codebase.
* **State.** A null object with state (a counter, a list) is not a null object anymore, and it can't be shared safely.

## Pros

* The `null` checks disappear, and the client code gets shorter and clearer.
* All variants are treated in the same way (polymorphism).
* The default "do nothing" behaviour is in one place, and it can be tested.
* The risk of `NullReferenceException` goes down.
* It follows the Open/Closed principle: a new "empty" behaviour is a new class, not a change in the client.

## Cons

* It can hide bugs, because a missing object doesn't fail loudly.
* An extra class for each abstraction.
* A shared instance is safe only when the null object has no state.
* The caller can't tell "nothing" from "a real result", unless it has a way to ask.

## In .NET

* **`NullLogger`** in `Microsoft.Extensions.Logging.Abstractions` is this exact example. `NullLogger.Instance`, `NullLogger<T>.Instance` and `NullLoggerFactory.Instance` are shared objects that drop every message, and they are common in tests and in optional logging.
* **`Stream.Null`, `TextWriter.Null`, `TextReader.Null`** are null objects for streams and text I/O. The writers accept writes and discard them, like `/dev/null`. The readers return no data, as if the input had ended.
* **`Array.Empty<T>()` and `Enumerable.Empty<T>()`** return an empty collection, so you don't return `null` for "no items". Returning an empty collection is the null object idea in its simplest form.
* **`Task.CompletedTask` and `CancellationToken.None`** are neutral values: a task that is already done, and a token that never cancels.
* **Nullable reference types** (`string?`) and `?.` are the other way to deal with `null`. They show where `null` is possible, and the compiler warns about unchecked use. They don't remove the need for the pattern, they work well with it.
* **Dependency injection:** register the null object as the default implementation of an optional service, so the constructor can always ask for it.

## Compared with other patterns

* **Strategy**: a null object is often a strategy that does nothing (a "no discount" strategy).
* **Singleton**: a null object without state is a natural singleton, as here.
* **State**: an "empty" state can be a null object for the current state.
* **Option / Maybe**: Option makes the missing value visible in the type, and forces the caller to handle it. Null Object hides it behind the default behaviour. Use Option when the caller must decide, and Null Object when "nothing" is fine.
* **Proxy**: a proxy forwards to a real object. The null object has nothing to forward to.

## JavaScript

* JavaScript has two empty values, `null` and `undefined`, and both throw `TypeError` on a member access. A null object is a plain object with the same methods: `const nullLogger = { log() {} };`.
* Optional chaining (`logger?.log(msg)`) and the default parameter (`logger = nullLogger`) are the built-in shortcuts. The default parameter is the Null Object pattern in one line, but it works only for `undefined`, not for `null`.
* Duck typing means no interface is needed. Any object with the right methods will do, so the null object is just an object literal with empty functions.
* `Object.freeze` makes the shared null object safe from changes.
* A `Proxy` with a `get` trap that returns a no-op function can make a null object for any interface, but it also hides typos in method names, so use it with care.

## TypeScript

* Declare the interface, and let both the real object and the null object implement it: `const nullLogger: Logger = { log: () => {} };`. The compiler checks that the null object has every member.
* With `strictNullChecks`, a parameter of type `Logger | undefined` forces a check. Use a default (`logger: Logger = nullLogger`), so the body sees only `Logger`.
* `Readonly<T>` and `as const` keep the shared null object from being changed by accident. They are checked only at compile time, so add `Object.freeze` if you need protection at runtime.
* A union type with a discriminant (`{ kind: 'none' } | { kind: 'some', value: T }`) is the Option alternative, which makes the caller handle the missing case.
