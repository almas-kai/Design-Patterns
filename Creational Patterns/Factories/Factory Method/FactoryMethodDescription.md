# Factory Method Pattern

>Define an interface for creating an object, but let subclasses decide which class to instantiate. Factory method lets a class defer instantiation to subclasses.

This pattern lets you create different kinds of objects through an abstract base class. Subclasses decide what kind of objects are going to be created.

The *factory method* is literally a method (e.g. `CreateVehicle()`). It is declared in a base class (the creator) and overridden in subclasses (concrete creators), so the pattern relies on inheritance.

## When to use it

- You don't know in advance the exact types of objects your code will work with.
- You want subclasses to decide which objects are created, without changing the code that uses them.
- You want to add new product types without modifying existing code.

## Implementation details

When implementing you have to support two parallel class hierarchies:

1. Hierarchy of products.
2. Hierarchy of creators (factories).

The first one defines the different classes (products) that you want to create objects from, and that have something in common. You extract this "something in common" to an **interface**, and all your products must implement it. For example, all vehicles can move, so it makes sense to create an interface called `IVehicle` (`IMove` actually makes more sense, but you can add other logic that different types of vehicles have in common) with one method, `Move()`. Other classes (products, e.g. `Car`, `Truck`, and so on) have to implement that interface.

The second one defines one **abstract superclass** (the creator) that is the general type your clients work with. It declares the factory method that concrete creators override to create specific objects, and it may contain additional members with business logic that uses the created product. The factory method must return the general product interface. For example, `AbstractVehicleFactory` declares one method, `CreateVehicle`, that concrete creators (`CarFactory`, `TruckFactory` and so on) override. All different `CreateVehicle`s return `IVehicle`.

When you use it, you pass an instance of a concrete creator to the client code. The client works with it through the abstract superclass, and the concrete creator is the one that instantiates the product.

```csharp
AbstractVehicleFactory factory = new CarFactory();
IVehicle vehicle = factory.CreateVehicle(); // a Car, but the client only knows IVehicle
vehicle.Move();
```

This pattern also works with asynchronous creation: constructors can't be `async`, but a factory method can return a `Task` of the product, so any async setup can happen inside it.

## What it gives?

Let's consider what advantages this pattern gives:

1. It utilizes polymorphism and avoids tight coupling: client code depends on abstractions (`IVehicle`, `AbstractVehicleFactory`), not on concrete classes like `Car` or `Truck`.
2. It follows the Open/Closed Principle (OCP): you can add a new product (and its creator) without changing existing code.
3. It encapsulates object creation logic, so client code doesn't need to worry about instantiation details.
4. It keeps creation in one place. Product-specific setup (configuration, initial state) can live inside the concrete creator instead of being repeated across the code base.

## Preventing direct instantiation

The pattern itself doesn't stop a client from bypassing the factory: if `Car` is `public` with a `public` constructor, anyone can write `new Car()`. To enforce the use of the factory, rely on access control:

- Make product constructors `internal` so code outside the assembly can only get a product through the factory.
- Use nested classes for strict enforcement, even inside the same assembly. A nested class can access the private members of its containing class, but not the other way around. So either give the product a `private` constructor and nest the factory inside it, or nest a `private` product class inside the factory (it implements the `public` interface, so clients can't name it). The trade-off is that the product becomes coupled to its factory, and files get harder to read and test. With Factory Method, each concrete creator would have to hide its own product, which is possible but harder to follow.
- Make the concrete products `internal` and expose only the `public` product interface, so clients can't even name the concrete classes.
- Declare the factory method `protected` when the creator has its own operation that uses the product, so clients go through that operation and don't call the factory method directly.

## Drawbacks

The code becomes more complex. You have to maintain two parallel hierarchies, and every new product usually requires a new creator subclass as well.

## JavaScript

* The classic form works with classes: the base class method is overridden by subclasses.
* Since functions are values, the factory function is often passed in as a parameter instead, which removes the parallel hierarchy.
* There are no abstract methods. The base method can `throw` as a "not implemented" guard.

## TypeScript

* `abstract` classes and `abstract` methods exist, so a subclass that forgets to implement the factory method is a compile error. They are erased at runtime, though.
* A `protected` constructor helps to keep products from being created directly, but only at compile time.
