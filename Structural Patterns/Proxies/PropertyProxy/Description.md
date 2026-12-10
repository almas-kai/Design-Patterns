# Property Proxy

Also known as: Observable Property, Property Wrapper.

A property proxy is a small generic class that stands in for a plain field or property. The owner holds a `Property<T>` instead of a `T`, and every read and write goes through it. This is the Proxy pattern applied to a single value, not to a service.

Example: a `Creature` with `Agility` and `Strength`. Both are `Property<int>` with the rule "1 to 20", written once. Subscribers are told about every real change. See `Program.cs`: the same value written twice raises one event, an out-of-range write is rejected, and one `Boost` method works on any stat because the property is an object.

## The problem it solves

Behavior around a value (validation, change notification, logging, dirty tracking) normally ends up as setter code copied into every property. A property proxy keeps it in one class and makes the property something you can pass around, store in a list, or subscribe to.

## Roles

* **Property proxy** (`Property<T>`): holds the value, and exposes it through `Value`. Runs the validation rule, and raises `Changed`.
* **Owner** (`Creature`): exposes the proxies as get-only members.
* **Client** (`Program.cs`): reads and writes through `Value`, and subscribes to `Changed`.

## Implementation steps

1. Create a generic class with a private field and a `Value` property.
2. Put the extra behavior in the setter: compare with the current value, validate, store, notify.
3. Add an implicit conversion **to** `T`, so reading looks like using a plain value.
4. In the owner, expose each proxy as a get-only property or a `readonly` field, and give each one its own rule.

## Pitfalls

* **Do not add an implicit conversion from `T`.** It looks convenient (`creature.Agility = 12`), but if the member is settable, this replaces the proxy with a new one and silently drops its subscribers and validation. A get-only member makes the assignment a compile error, and the compiler then points you to `.Value`.
* **Equality and hash codes.** If the proxy compares by value, its hash code changes with the value, which breaks dictionaries and sets. Compare the `Value`s, not the proxies.
* **Subscribers can keep the owner alive.** The event holds a reference to each handler.
* **Not thread-safe** unless you add locking.

## Pros

* The rule is written once, and used by every property of that kind.
* A property becomes a first-class object: it can be passed, stored, and observed.
* The owner class stays free of setter boilerplate.

## Cons

* One extra object per property, and an extra indirection on every access.
* Usage is `x.Agility.Value` instead of `x.Agility`, and the implicit conversion hides it only for reads.
* Serializers, ORMs, and data binding expect plain properties, so they need extra help.

## In .NET

* `INotifyPropertyChanged` is the built-in way to notify about changes. WPF, MAUI, and Blazor binding use it. A property proxy can raise it for you.
* `ObservableCollection<T>` is the same idea for collections.
* Source generators (such as CommunityToolkit.Mvvm's `[ObservableProperty]`) write the boilerplate, so you get a plain property with notification and no wrapper object.
* The C# 14 `field` keyword lets a setter use the compiler-generated backing field, which covers simple cases without a proxy.

## Compared with other patterns

* **Proxy**: the same idea, but for one value. A classic proxy shares the subject's interface, a property proxy does not.
* **Observer**: the `Changed` event is an Observer. The property proxy combines it with validation.
* **Decorator**: also wraps, but adds behavior to an object that keeps its interface.
* **Value proxy**: gives an immutable value its own type and meaning (`Percentage`), while a property proxy controls access to a mutable slot. See `../ValueProxy`.
* **Composite proxy**: stands in for a whole object whose fields live in shared arrays, to keep an object-style API over a fast memory layout. See `../CompositeProxy`.

## JavaScript

* The built-in `Proxy` with a `set` trap does the same for every property of an object at once: validate, then notify, then forward with `Reflect.set`. This is how Vue 3 reactivity works.
* For a single value, a class with a `get value` and `set value` accessor, or a closure, is enough.

## TypeScript

* `Property<T>` maps directly to a generic class with `get value(): T` and `set value(v: T)`.
* `new Proxy<T>(target, handler)` keeps the type `T`, but the compiler doesn't check what the handler does.
