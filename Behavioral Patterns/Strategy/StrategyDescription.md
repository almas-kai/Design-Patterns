# Strategy Pattern

Also known as: Policy.

Strategy defines a family of algorithms, puts each one in its own class behind a common interface, and makes them interchangeable. The object that uses them (the context) doesn't know which one it has, and the client can swap it at run time.

Example: a `ShoppingCart` has a subtotal and calculates the total through an `IDiscountStrategy`. `NoDiscount`, `PercentageDiscount` and `FixedAmountDiscount` each implement `Apply(price)`. The cart starts with `NoDiscount`, and `SetDiscount` replaces it. `Program.cs` prints the total at the start and after each of the three swaps. The last one shows that a strategy can protect its own rule: `FixedAmountDiscount` never returns less than zero.

## The problem it solves

A class can do one job in several ways, and the way is chosen at run time. The easy solution is a `switch` or an `if` chain inside the class: "if percentage, do this, else if fixed, do that". Every new way means editing that class, the class grows, and all the algorithms are mixed into one place and tested together. With the pattern, each algorithm is its own small class, the cart only calls the interface, and a new discount is a new class.

## When to use it

Use it when you notice one of these signs:

* **A class has a `switch` or `if` chain** that picks one of several algorithms.
* **Several classes differ only in how they do one thing,** and the rest is the same.
* **The algorithm must change at run time,** for example by user choice, settings, or data.
* **You want to hide the algorithm's details** (its data and helpers) from the class that uses it.
* **You want to test each algorithm alone.**

Skip it when:

* There are only two or three ways and they rarely change. A `switch` expression is shorter.
* The algorithm is one short expression. Pass a delegate (`Func<decimal, decimal>`) instead of writing a class.
* The algorithm never changes at run time. A plain method, or a static strategy (see "Dynamic and static strategies" below), is enough.

## Roles

* **Context** (`ShoppingCart`): holds a reference to a strategy, delegates the work to it, and has a way to replace it.
* **Strategy interface** (`IDiscountStrategy`): the one operation all algorithms share.
* **Concrete strategy** (`NoDiscount`, `PercentageDiscount`, `FixedAmountDiscount`): one algorithm each. It gets its own settings, if it has any, through the constructor.
* **Client** (`Program.cs`): picks a strategy and gives it to the context.

## Implementation steps

1. Find the algorithm that has several variants, usually a `switch` or an `if` chain.
2. Declare the strategy interface with the one method the context needs. Pass in everything the algorithm needs as parameters (as here), or let the context pass itself.
3. Write one class per variant. Give it its own settings (like the percentage) through the constructor.
4. In the context, add a field of the interface type and give it a safe default (here `NoDiscount`, not `null`).
5. Add a way to replace the strategy: a setter method, a property, or a constructor parameter if it never changes.
6. Make the context call the strategy instead of doing the work itself.
7. Let the client pick the strategy and give it to the context.

### Dynamic and static strategies

* **Dynamic** (this example, classic GoF): the context holds the strategy as an interface field. It can be swapped at any time, and each call goes through the interface (a virtual call).
* **Static**: the strategy is a generic type parameter, such as `ShoppingCart<TDiscount> where TDiscount : IDiscountStrategy`. It is fixed at compile time and can't be swapped later. If `TDiscount` is a struct, the JIT compiles a separate copy of the code for it and can inline the call (class type arguments share one copy). With a different interface that declares `static abstract decimal Apply(decimal price);`, the strategy needs no instance at all (`TDiscount.Apply(price)`), but then it can't take settings like `PercentageDiscount`'s percentage. C++ calls this policy-based design.
* Pick dynamic when the choice depends on run-time data. Pick static when the choice is known in code and the call is hot enough that the speed matters.

## Pitfalls

* **The client must know the strategies.** It has to know what the strategies do to pick the right one. If the choice is complex, move it to a small factory so the `switch` lives in one place.
* **A `null` strategy.** The context calls it without checking. Give the field a default (Null Object, like `NoDiscount`) and don't accept `null` in the setter.
* **The interface doesn't fit every strategy.** If one strategy needs data that the others don't, the parameters grow. Put the data in the strategy's constructor, or pass the context itself, but not too much.
* **Strategies that keep state.** Stateless strategies can be shared and reused. A strategy that holds data for one context (for example, a running total) must not be shared between contexts.
* **Mixing the pattern with state.** If the strategies change themselves based on what happened, you probably want State, not Strategy.
* **Money and rounding.** `PercentageDiscount` returns a result with many decimals for some prices. Decide where to round, and do it in the same place for all strategies.
* **One class per tiny function.** Several one-line classes can be noise. If a strategy is a short lambda and has no settings, a delegate is clearer.

## Pros

* Each algorithm is in its own class and can be tested alone (Single Responsibility).
* New strategies don't change the context (Open/Closed).
* The `switch` or `if` chain disappears from the context.
* The strategy can be swapped at run time (in the dynamic form).
* It uses composition instead of inheritance. The context isn't tied to one algorithm by a base class.

## Cons

* More classes and more files, even for a simple algorithm.
* The client must know the differences between strategies to choose one.
* The context and the strategy must agree on one interface, which can grow unevenly.
* Overkill when the algorithms are few and rarely change.

## In .NET

* **Delegates are strategies.** `Func<T, TResult>`, `Comparison<T>` and `Predicate<T>` are a strategy with one method and no class. `list.Sort((a, b) => a.Age.CompareTo(b.Age))` passes the algorithm.
* **`IComparer<T>`.** The classic example. `List<T>.Sort`, `Array.Sort` and `SortedDictionary` take an `IComparer<T>` to decide the order. `StringComparer.OrdinalIgnoreCase` and `Comparer<T>.Create` are ready-made strategies.
* **`IEqualityComparer<T>`.** `Dictionary`, `HashSet` and LINQ methods such as `Distinct` and `GroupBy` take one to decide what "equal" means.
* **LINQ key selectors.** The lambda in `OrderBy(x => x.Name)` is a strategy for choosing the sort key.
* **`JsonNamingPolicy`.** Assigned to `JsonSerializerOptions.PropertyNamingPolicy` (for example `JsonNamingPolicy.CamelCase`), it decides how property names are written.
* **Dependency injection.** Register several implementations of one interface and choose one by configuration. .NET 8 added keyed services (`AddKeyedSingleton`, `[FromKeyedServices]`) for choosing by key.

## Compared with other patterns

* **State**: the structure is the same, the intent is different. The client picks a strategy, and strategies usually don't know each other. States switch themselves as the object lives, and they often know the next state.
* **Template Method**: it changes parts of an algorithm through inheritance, at compile time. Strategy replaces the whole algorithm through composition, usually at run time.
* **Decorator**: it adds behavior around an object and keeps the same interface. Strategy replaces the behavior inside the context.
* **Command**: it also turns an action into an object, but a command is a request that can be queued, logged or undone. A strategy is a different way to do the same job.
* **Bridge**: it has a similar structure, but it separates an abstraction from its implementations at design time. Strategy is for swapping one algorithm.
* **Factory Method and Simple Factory**: they often create the strategy for the client, so the `switch` is in one place.
* **Null Object**: a strategy that does nothing, like `NoDiscount`, is a good default.
* **Flyweight**: stateless strategies can be shared as single instances.

## JavaScript

* Functions are values, so a strategy is usually just a function: `const half = price => price / 2`. The context stores it and calls it. A class per strategy is rarely needed.
* A common form is an object that maps names to functions, such as `const discounts = { none: p => p, half: p => p / 2 }`, and picking `discounts[name]`. This replaces the `switch`.
* The built-ins use the same idea: `array.sort(compareFn)`, `map`, `filter` and `reduce` take the algorithm as an argument.

## TypeScript

* Type the strategy as a function type: `type DiscountStrategy = (price: number) => number`. An interface with one method works too, when a strategy has settings and needs a class.
* Key the map by a union of names, such as `Record<'none' | 'half', DiscountStrategy>`. Adding a name to the union makes the compiler ask for the new strategy.
* Generics can tie the strategy to the data type: `type Comparer<T> = (a: T, b: T) => number`.
