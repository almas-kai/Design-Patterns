# Value Proxy

Also known as: Value Object, Strong Type, Wrapper Type.

A value proxy is a small immutable type that stands in for a plain value, such as a `decimal` or an `int`, and gives it a meaning. The rest of the code works with `Percentage` instead of a bare number, so the compiler and the type itself decide what is allowed. This is the Proxy pattern applied to a value, not to a service. "Value proxy" is not a Gang of Four term, and in most sources the same idea is called a value object or a strong type.

Example: `Percentage`. A `decimal` can mean "0.2", "20", or "20 percent", and nothing tells you which. A `Percentage` can only mean one thing. See `Program.cs`: `20.Percent()` creates it, `vat.Of(price)` and `price.IncreaseBy(vat)` read like the sentence they stand for, and a discount over 100% is rejected.

## The problem it solves

Plain numbers carry no meaning. A method that takes a `decimal rate` can be called with 0.2 or with 20, and both compile. Formatting (`20%`), equality, ordering, and the rules for valid values end up copied into every place that touches the number. A value proxy keeps them in one type and makes the wrong call impossible to write.

## When to use it

Use a value proxy when you notice one of these signs:

* **A raw number has several possible meanings.** A `decimal rate` could be 0.2 or 20. A `double` could be meters or feet, and an `int` could be cents or dollars. If you have ever had to check which form a number was in, you want a type for it.
* **The same rule is copied around.** Validation, formatting, or conversion for that value appears in several places, for example `x * 100 + "%"` repeated in the UI, the logs, and the reports.
* **Arguments can be swapped without the compiler noticing.** A method like `Charge(decimal amount, decimal tax, decimal discount)` accepts them in any order. Distinct types make a wrong call a compile error.
* **The value has its own operations.** You keep writing helper code like "increase by x percent" or "add two durations". That code belongs on the type.
* **Equality or ordering has a domain meaning.** For example, 50% should equal a 0.5 fraction.
* **The same bug has already happened.** Someone passed 20 where 0.2 was expected, and it reached production.

Skip it when:

* The number is used once or twice and has no rules or operations.
* It is a plain count or index, like `retryCount`. It has no ambiguity and nothing to protect.
* The data goes straight to a serializer or a database and no domain logic touches it. The wrapper then adds conversion code and no benefit.

A rule of thumb: if you name a variable `percentValue`, `priceInCents`, or `distanceMeters` to remember what the number means, that name wants to be a type.

If something has to react to access (notify on change, validate on write), you want a property proxy, not a value proxy.

## Roles

* **Value proxy** (`Percentage`): holds the value in one fixed form (a fraction), creates it through named factories, and defines equality, ordering, arithmetic, and formatting.
* **Extension methods** (`PercentageExtensions`): `Percent`, `Of`, `IncreaseBy`, `DecreaseBy`, and `PercentOf`. They add no state, so they stay outside the struct and make calls read like a sentence.
* **Client** (`Program.cs`): uses `Percentage` and never touches the raw fraction.

## Implementation steps

1. Create an immutable `readonly struct` (or a sealed class) with the value in one fixed form, and a private constructor.
2. Add named factories (`FromFraction`, `FromPoints`), so the caller says which form the number is in. Validate here if the type has rules.
3. Give it value equality. A `readonly record struct` generates `Equals`, `GetHashCode`, `==`, and `!=`.
4. Add `IComparable<T>`, the comparison operators, the arithmetic that makes sense, and a `ToString` that shows the value in its natural form (`20%`).
5. Put operations that read well as sentences into extension methods.

## Pitfalls

* **Decide what is valid.** `Percentage` allows any value, because "grew by 150%" is true. `DecreaseBy` has its own rule, because a discount over 100% makes no sense. The rule belongs to the operation, not always to the type.
* **Extension receivers are not converted implicitly.** `20.Percent()` needs an `int` overload, and `decimal` alone is not enough.
* **`default` is a valid value.** A struct can always be created with `default`, so `default(Percentage)` is 0%. Choose a representation where that is sensible.
* **Mind the precision.** `decimal` is exact for money and percentages. `double` rounds, so equality checks can fail.
* **Keep the type small.** Every operator added is a rule to keep correct.

## Pros

* The meaning is in the type, so the compiler catches "0.2 versus 20" mistakes.
* Formatting, equality, ordering, and rules are written once.
* Immutable value types are safe to share, and a `readonly struct` doesn't allocate on the heap.
* Calls read like the domain: `price.IncreaseBy(vat)`.

## Cons

* An extra type for something that is "just a number", and wrapping and unwrapping at the edges.
* Serializers, ORMs, and data binding expect plain values, so they need a converter.
* Easy to over-engineer: not every `decimal` needs its own type.

## In .NET

* `TimeSpan`, `DateOnly`, `Guid`, and `decimal` itself are all value types that give meaning to raw numbers or bytes.
* Generic math interfaces (`IComparisonOperators<,,>`, `IAdditionOperators<,,>`) let a value type declare its operators, so it works in generic numeric code.
* `record struct` gives value equality for free.
* Libraries such as Vogen and StronglyTypedId generate these wrapper types.
* EF Core value converters map a value proxy to a plain column.

## Compared with other patterns

* **Property proxy**: controls how a mutable value is accessed (validation, `Changed` event). A value proxy gives an immutable value its own type and behavior. It has no events.
* **Proxy**: the classic one shares an interface with a real object and controls access to it. A value proxy has no real subject behind it, it replaces the raw value.
* **Flyweight**: shares one object for many identical values to save memory. A value proxy is about meaning, though small value types (`Percentage`) are cheap anyway.
* **Composite proxy**: a handle for one item of a structure of arrays. A value proxy gives a number meaning, a composite proxy gives a layout an object-style API. See `../CompositeProxy`.
* **Adapter**: converts an incompatible interface. A value proxy converts between forms of a value (`FromFraction`, `FromPoints`).

## JavaScript

* There is no struct or value equality: two objects with the same content are never `===`. Compare through a method, or use a primitive such as a number or a string for the value.
* Freeze the instance (`Object.freeze`) or use private fields so it stays immutable.
* Extension methods don't exist. Use methods on the class, or plain functions such as `increaseBy(price, vat)`. Extending `Number.prototype` is possible but is discouraged.
* `Intl.NumberFormat` with `style: "percent"` is the built-in way to format percentages.

## TypeScript

* A branded type (`type Percentage = number & { readonly __brand: "Percentage" }`) gives a compile-time-only value proxy: no wrapper object exists at runtime, and a plain `number` is rejected where a `Percentage` is expected.
* A factory function validates the value and returns the branded type, which is the equivalent of the private constructor and named factories in C#.
