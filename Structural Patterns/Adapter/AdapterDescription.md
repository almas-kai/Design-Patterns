# Adapter Structural Pattern

The Adapter lets objects with incompatible interfaces work together. It wraps one class and exposes it through the interface that the client expects. It changes the interface and the data shape, not the behaviour.

## When to use it

* When you want to use a third-party library or legacy class, but its interface doesn't match what your code works with.
* When you can't (or don't want to) change the foreign class.
* When you want to keep the conversion logic in one place, instead of spreading it across your business code.

## How it works?

Suppose your system works with `IProductImporter` and `AutoPart`. Then you need parts from a third-party class (`ThirdPartyCatalog`) that has another method name and returns its own type (`ThirdPartyPart`: other property names, the quantity is a string, the price is in cents).

1. **Target** (`IProductImporter`): the interface the client works with.
2. **Adaptee** (`ThirdPartyCatalog`): the useful class with the incompatible interface. We don't change it.
3. **Adapter** (`ThirdPartyCatalogAdapter`): implements the target and takes the adaptee in its constructor. When the client calls `GetAutoParts()`, the adapter calls `FetchItems()` and converts every `ThirdPartyPart` into an `AutoPart`.
4. **Client** (`Program.PrintParts`): works only with `IProductImporter`, so it doesn't know whether it is talking to our own importer or to an adapted one.

Note that the adaptee must not depend on our types (`AutoPart`). If it already returned our types, there would be almost nothing to adapt.

## Two types of adapters

* **Object adapter** (used here): uses composition, the adapter holds the adaptee.
* **Class adapter**: the adapter inherits from both the target and the adaptee. It requires multiple class inheritance, which C# doesn't support, so in C# you use the object adapter.

## Pros and cons

Pros:

* SRP: the conversion logic is isolated in one class.
* OCP: you add new adapters without changing the client or existing code.
* You can reuse a class you can't modify.

Cons:

* One more class, and an extra level of indirection.
* Sometimes it is simpler to change the service class, if you own it.

## Compared to similar patterns

* **Facade** defines a new, simpler interface for a whole subsystem. Adapter makes an existing interface match one that already exists.
* **Decorator** keeps the same interface and adds behaviour. Adapter changes the interface.
* **Bridge** is designed up front to separate abstraction from implementation. Adapter is applied afterwards to make existing, incompatible things work together.

## JavaScript

* Duck typing means no target interface is needed. The adapter is a small object or function that exposes the method names the client expects and calls the adaptee inside.
* A `Proxy` can adapt dynamically, for example by mapping every call to a differently named method.

## TypeScript

* The target is an `interface`, and the adapter `implements` it, so the compiler checks that every method is mapped.
* A `Proxy` is typed loosely, so you often have to cast the result back to the target type.
