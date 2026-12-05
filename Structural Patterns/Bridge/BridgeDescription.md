# Bridge Structural Pattern

Bridge splits a class that grows in two independent directions into two separate hierarchies: an **abstraction** and an **implementation**. The abstraction holds a reference to the implementation and delegates the low-level work to it. Both hierarchies can then be extended on their own.

Example: `Character` (Archer, Swordsman) is the abstraction, `IWeapon` (Sword, Bow, Staff) is the implementation. Without Bridge you would need a class for every combination (ArcherWithBow, ArcherWithSword, ...). With Bridge, 2 characters and 3 weapons are 5 classes, not 6, and every new type adds one class instead of a whole row or column.

## Roles

* **Abstraction** (`Character`): defines the high-level interface and holds the reference to the implementor.
* **Refined abstraction** (`Archer`, `Swordsman`): variations of the high-level logic. They add their own behaviour (the archer's 1.5x bonus, the swordsman's +5) and use the weapon for the rest.
* **Implementor** (`IWeapon`): the interface for the low-level part. It doesn't have to match the abstraction's interface.
* **Concrete implementor** (`Sword`, `Bow`, `Staff`): the actual implementations.
* **Client** (`Program`): creates the abstraction, passes a concrete implementor to it, and works only with the abstraction.

## Implementation steps

1. Find the two independent dimensions in your class (e.g. "what kind of character" and "what weapon it uses").
2. Define the operations the abstraction needs from the implementation, and put them in an interface.
3. Create the concrete implementations of that interface.
4. In the abstraction, add a field of the implementor type and take it through the constructor (a setter or `Equip` method enables run-time switching).
5. Create refined abstractions if needed.

## Pros

* OCP: new abstractions and new implementations can be added independently of each other.
* Avoids the class explosion of inheritance (N x M classes become N + M).
* The implementation can be switched at run-time (`Equip`).
* SRP: the high-level logic and the platform/low-level details are separated.

## Cons

* More indirection and more types. It is overkill for a class with only one dimension of change.
* It has to be planned at the start, because splitting an existing class afterwards is hard.

## Compared with other patterns

* **Adapter** makes two existing, incompatible interfaces work together and is applied after the fact. Bridge is designed up front so that the two sides can evolve separately.
* **Strategy** looks the same structurally (an object delegates to an interchangeable object). Strategy swaps one algorithm inside one class. Bridge splits a whole class hierarchy in two.
* **Abstract Factory** can create and configure the right implementor for the abstraction.

## When to use it

1. A class has more than one reason to be extended (two orthogonal dimensions).
2. You need to switch the implementation at run-time.
3. You want to share one implementation among several abstractions.
4. Both the abstraction and the implementation should be extensible by subclassing.

## JavaScript

* The implementor is passed into the abstraction (constructor or setter), exactly as in C#. Duck typing replaces the interface.
* When the implementor has one operation, a plain function often replaces the whole implementor class.

## TypeScript

* The implementor is an `interface`. Because typing is structural, any object with the right shape works as an implementor, with no `implements` needed.
