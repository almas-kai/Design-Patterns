# Simple Factory Pattern

Simple factory pattern is a member of the factory design patterns family. This pattern abstracts and hides the instantiation logic from the client code.

Note that Simple Factory is not one of the GoF patterns, and it is not the same as [Factory Method](../Factory%20Method/FactoryMethodDescription.md). It is a single class (or method) that decides which product to create, while Factory Method delegates that decision to subclasses.

## When to use it

- The set of products is small and rarely changes.
- You want to keep instantiation logic out of the client code, without the overhead of a class hierarchy.

## Implementation Details

1. Define a base class (or interface) for the various types of products.
2. Define a factory class (often `static`) with a method that returns the appropriate product based on the input parameters. The method returns the base class (or interface) defined in step one.
3. Implement the factory so that it returns the correct product. This can be a single method that determines the product based on the provided input (e.g. with a `switch`), or a separate method per product (e.g. `GetPhoneProduct`, `GetComputerProduct`), where each method constructs its specific product in its own way.
4. The client code uses the factory class instead of instantiating a product directly.

```csharp
IProduct myPhone = Factory.GetProduct("phone");
Console.WriteLine(myPhone.GetProductDescription());
```

## Preventing direct instantiation

The pattern itself doesn't stop a client from bypassing the factory: if `Phone` is `public` with a `public` constructor, anyone can write `new Phone()`. To enforce the use of the factory, rely on access control:

- Make product constructors `internal` so code outside the assembly can only get a product through the factory.
- Use nested classes for strict enforcement, even inside the same assembly. A nested class can access the private members of its containing class, but not the other way around. So either give the product a `private` constructor and nest the factory inside it, or nest a `private` product class inside the factory (it implements the `public` interface, so clients can't name it). The trade-off is that the product becomes coupled to its factory, so one product can't easily be created by several factories, and files get harder to read and test.
- Make the concrete products `internal` and expose only the `public` product interface, so clients can't even name the concrete classes.

## Pros

1. SRP is respected. The factory class is responsible for object instantiation.
2. The creation process is abstracted away: client code depends on the product interface, not on concrete classes.
3. It is simple: one class, no hierarchies.

## Cons

1. OCP is violated. When you add a new product, you need to change the factory class. Factory Method solves this by moving the creation into subclasses.
2. Scalability can be a problem if your factory is responsible for the creation of a lot of products.
3. If the product is selected by a string, an unknown or mistyped value is only detected at runtime. Using an `enum` or a separate method per product moves that check to compile time.

## JavaScript

* A plain function that returns an object is already a simple factory, and it doesn't need `new`.
* A lookup object (key to function or constructor) replaces the `switch`, and adding a product means adding an entry, which also fixes the OCP problem.

## TypeScript

* A union of string literals as the key (`type Kind = "car" | "bike"`) turns a mistyped key into a compile error, which fixes the runtime-string problem from the cons.
* A `Record<Kind, () => Product>` lookup makes the compiler require an entry for every kind.
