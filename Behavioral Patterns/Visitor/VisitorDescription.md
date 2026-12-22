# Visitor Pattern

Visitor lets you add a new operation to a group of related classes without changing those classes. The operation lives in a separate visitor class, which has one method for each class in the group.

Example: `Tank` is the base class, with `LightTank`, `MediumTank` and `HeavyTank`. `IVisitor` has one `Visit` overload per tank. `ArmorPiercingShellVisitor` is an operation that damages a tank, by 30, 20 or 10 depending on its type. `ReportVisitor` is a second operation that prints the tank's state. Each tank implements `Accept(IVisitor)` by calling `visitor.Visit(this)`. `Program.cs` takes a list of tanks, reports them, hits them, and reports them again, using the same `Accept` call each time. The light tank has 25 HP, so the 30 damage destroys it.

## The problem it solves

You have a hierarchy of classes and you need many different operations on it: reports, damage, export, validation. If each operation is a method in the classes, the classes grow with every new operation, and one operation is spread over many classes. With the pattern, each operation is one visitor class that holds the code for every type, and the element classes stay small.

## When to use it

Use it when you notice one of these signs:

* **You need to run an operation on all objects of a hierarchy,** and the operation depends on the concrete type of each object.
* **New operations appear often, but the set of classes rarely changes.**
* **An operation doesn't belong in the classes,** for example it is used by one feature only, and you want to keep the classes clean.

Skip it when:

* The classes change often. Each new class forces a change in the interface and in every visitor.
* There is only one operation. A method on the classes is simpler.
* The operation only needs the common members of the base class. Call them directly.
* A `switch` with pattern matching is enough (see "Compared with other patterns").

## Roles

* **Visitor** (`IVisitor`): the interface with one `Visit` method per concrete element type.
* **Concrete visitor** (`ArmorPiercingShellVisitor`, `ReportVisitor`): one operation. It implements every `Visit` method.
* **Element** (`Tank`): the base class. It declares `Accept(IVisitor)`.
* **Concrete element** (`LightTank`, `MediumTank`, `HeavyTank`): implements `Accept` by calling the `Visit` overload for its own type and passing `this`.
* **Client** (`Program.cs`): creates the visitors and passes them to the elements.

## Implementation steps

1. Make sure the hierarchy is stable, and that the elements expose what the visitors need.
2. Declare the visitor interface with one `Visit` method per concrete element type.
3. Declare `Accept(IVisitor)` as abstract in the element base class.
4. In every concrete element, implement `Accept` as `visitor.Visit(this)`. Don't put it in the base class. There `this` has the base type, and the compiler can't pick the right overload.
5. Write one concrete visitor per operation.
6. In the client, call `element.Accept(visitor)` for each element.

## Pitfalls

* **Double dispatch.** The pattern needs two steps. `Accept` is virtual, so the run-time type of the element chooses the concrete `Accept`. Inside it, `this` has the exact type, so the compiler chooses the matching `Visit` overload. This is why the call is `tank.Accept(visitor)` and not `visitor.Visit(tank)`: with a `Tank` variable, `visitor.Visit(tank)` would not compile, because no `Visit(Tank)` exists.
* **A new element type breaks every visitor.** Adding `ArtilleryTank` to the interface makes each visitor fail to compile with CS0535 until it gets the new method. This is also a benefit, because no visitor can forget the new type.
* **A new element must implement `Accept`.** Because `Accept` is abstract, a tank without it is a compile error (CS0534).
* **Encapsulation.** Visitors can only use what the elements make public (or `internal`). To support visitors you may have to expose members you wanted to hide.
* **State between visits.** A visitor can keep a state, for example a counter or a total, so it can collect a result across many elements. Then one instance must not be shared by several threads or reused without a reset.
* **Traversal.** The pattern doesn't say how to walk through the structure. Here the client loops over a list. For a tree, the element's `Accept` (or the visitor) must also visit the children.

## Pros

* New operations are added without changing the element classes (Open/Closed Principle).
* One operation is in one class, and the element classes don't get operation code (Single Responsibility Principle).
* A visitor can keep a state while it goes through the elements.

## Cons

* Adding an element class requires a change in the visitor interface and in all visitors.
* Visitors can break the encapsulation of the elements, because they need access to the elements' members.
* The code is harder to follow than a method call, because of the two-step call.

## In .NET

* **`ExpressionVisitor`.** An abstract class in `System.Linq.Expressions` for traversing, examining or copying an expression tree. Its `Visit(Expression)` method dispatches the expression to one of the more specialized methods, such as `VisitBinary`, `VisitConstant` and `VisitMethodCall`. You inherit it and override only the node types you care about.

## Compared with other patterns

* **Pattern matching (`switch`)**: In C#, `tank switch { LightTank => ..., MediumTank => ..., HeavyTank => ... }` does the same job in one place without `Accept` and without an interface. The cost: the compiler doesn't know the hierarchy is closed, so the `switch` always warns (CS8509) unless it has a `_` case, and a new type is never flagged. An unhandled type throws `SwitchExpressionException` at run time. With a visitor, a new type is a compile error. Use the `switch` for one or two operations, and the visitor when there are many operations or you need the compile-time check.
* **Iterator**: the iterator walks through the elements, the visitor does the work on each one. They are often used together.
* **Composite**: a visitor is a common way to run an operation over a whole Composite tree.
* **Strategy**: a strategy replaces one algorithm of one object. A visitor is one algorithm with a separate variant for each type of object it meets.

## JavaScript

* JavaScript has no method overloading. If a class has two methods with the same name, the last one replaces the first. So give each visit method its own name: `visitLightTank(tank)`, `visitMediumTank(tank)`. Each element calls its own: `accept(visitor) { visitor.visitLightTank(this); }`.
* Nothing checks that a visitor has all the methods. A visitor with a missing method fails at run time, when the first element of that type calls it.
* A function that checks `instanceof` or a `type` field is the simple alternative when there are few types.

## TypeScript

* Declare the visitor as an `interface` with one method per element, and write `class ReportVisitor implements Visitor`. The compiler then reports an error (TS2420) if a visitor misses a method.
* Overloads don't help here. An overloaded function has one implementation, so the code has to branch on the type anyway. Keep separate method names, as in JavaScript.
* The alternative is a discriminated union. Give every element type a `kind` field, such as `kind: "light"`, make a union type from them, and write a `switch (tank.kind)`. Add a `default` branch that assigns the value to a variable of type `never`. When you add a new type to the union and forget the case, the compiler reports an error.
