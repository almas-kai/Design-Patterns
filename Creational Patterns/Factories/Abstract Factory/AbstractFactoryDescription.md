# Abstract Factory

It is a creational design pattern that focuses on delivering families of related products while hiding their concrete implementations.

## When to use it

- Your code has to work with several families of related products (e.g. the parts of an Android phone vs. the parts of an Apple phone).
- Products from one family are meant to be used together, and you want to guarantee that they are never mixed with products from another family.
- You want to hide the concrete product classes from the client code.

## Key Players

1. Products - the objects you want to create. Since this pattern focuses on families of products, each kind of product has its own base class (or interface), e.g. `IScreen` and `IProcessor`. Products may or may not interact with each other, but when they do, the Abstract Factory ensures that those interactions happen between compatible products from the same family.
2. Factories - each concrete factory delivers one family of products. The abstract factory declares one method per kind of product, and each method returns the abstract type of that product. Each concrete factory implements the abstract factory and is responsible for creating a consistent family of products. For example, `AndroidPhoneFactory` creates `ExynossCPU` and `Amoled`, and `ApplePhoneFactory` creates `AppleMCPU` and `IPS`.
3. Clients - work with abstract factories and abstract products, thus utilizing polymorphism. Sometimes a simple factory is combined with this pattern to deliver the concrete implementation of the abstract factory. In this situation clients don't need to initialize factories directly.

```csharp
AbstractPhoneFactory phoneFactory = MainFactory.GetAndroidFactory();
phoneFactory.GetProcessor().Embed();
phoneFactory.GetScreen().Create();
```

## Relation to Factory Method

Each method of an abstract factory (`GetScreen`, `GetProcessor`) is a factory method: it is declared in the abstract factory and overridden in the concrete ones. The difference is in the goal. Factory Method creates one kind of product, while Abstract Factory creates a whole family of related products.

## Preventing direct instantiation

The pattern itself doesn't stop a client from bypassing the factories: if `Amoled` is `public` with a `public` constructor, anyone can write `new Amoled()` and mix it with a product from another family. To enforce the use of the factories, rely on access control:

- Make product constructors `internal` so code outside the assembly can only get a product through a factory. 
- Make the concrete products `internal` and expose only the `public` product interfaces, so clients can't even name the concrete classes.
- Use nested classes for strict enforcement, even inside the same assembly. A nested class can access the private members of its containing class, but not the other way around. The trade-off is that products become coupled to their factory, and files get harder to read and test.

## Pros

1. Products from one family are guaranteed to be compatible with each other.
2. Client code is decoupled from the concrete products, and you can switch the whole family (the factory) at runtime.
3. SRP is respected: all the creation code of a family lives in one place.
4. OCP is respected when adding a new family: you add a new concrete factory and new products, and the existing code stays unchanged.

## Cons

1. Adding a new kind of product is hard. You have to change the abstract factory and every concrete factory, and implement the new product's hierarchy.
2. The code becomes more complex: the number of interfaces and classes grows quickly with every new family and every new kind of product.

## JavaScript

* A family is simply an object (or module) with several factory functions. Swapping the object swaps the whole family, and no interface is needed.
* There are no `private` or `internal` constructors. Restrict instantiation by not exporting the class from its module, by using closures, or by requiring a module-private `Symbol` token in the constructor. This is the JavaScript counterpart of the nested-class approach.

## TypeScript

* The family is an `interface` with one creation method per product, and each concrete factory `implements` it, so a factory that misses a product won't compile.
* `private` and `protected` constructors are compile-time only. Use `#private` fields or a module-private class when a real runtime guarantee is needed.
