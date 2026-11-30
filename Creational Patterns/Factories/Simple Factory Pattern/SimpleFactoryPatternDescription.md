# Simple Factory Pattern

Simple factory pattern is a member of the factory design patterns family. This pattern abstracts and hides the instantiation logic from the client code.

Note that Simple Factory is not one of the GoF patterns, and it is not the same as [Factory Method](../Factory%20Method/FactoryMethodDescription.md). It is a single class (or method) that decides which product to create, while Factory Method delegates that decision to subclasses.

## When to use it

- The set of products is small and rarely changes.
- You want to keep instantiation logic out of the client code, without the overhead of a class hierarchy.

## Implementation Details

1. Define a base class (or interface) for the various types of products.
2. Define a factory class (often `static`) with a method that returns the appropriate product based on the input parameters. The method returns the base class (or interface) defined in step one.
3. Implement the factory method so that it determines and returns the correct product based on the provided input (e.g. with a `switch`).
4. The client code uses the factory class instead of instantiating a product directly.

```csharp
IProduct myPhone = Factory.GetProduct("phone");
Console.WriteLine(myPhone.GetProductDescription());
```

## Pros

1. SRP is respected. The factory class is responsible for object instantiation.
2. The creation process is abstracted away: client code depends on the product interface, not on concrete classes.
3. It is simple: one class, no hierarchies.

## Cons

1. OCP is violated. When you add a new product, you need to change the factory class. Factory Method solves this by moving the creation into subclasses.
2. Scalability can be a problem if your factory is responsible for the creation of a lot of products.
3. If the product is selected by a string, an unknown or mistyped value is only detected at runtime. Using an `enum` or a separate method per product moves that check to compile time.
