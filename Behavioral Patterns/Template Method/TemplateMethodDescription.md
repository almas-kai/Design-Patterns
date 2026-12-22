# Template Method Pattern

Template Method defines the skeleton of an algorithm in a base class and lets subclasses fill in or change specific steps, without changing the order of the steps.

Example: `DataImporter` has a template method `Import(source)` that runs the steps in a fixed order: parse, validate, save, notify. `Parse` is abstract, so every subclass must provide it. `IsValid` is a hook with a default (the data must not be empty). `Save` is the same for all subclasses and is private. `OnImported` is an empty hook. `CsvImporter` parses comma-separated text and replaces `IsValid` to require at least two values. `JsonImporter` parses a JSON array, keeps the default `IsValid`, and uses `OnImported` to report the result. `Program.cs` runs four imports. Two are saved. Two are rejected: one by the changed hook, one by the default hook.

## The problem it solves

Several classes do the same job in the same order, but differ in a few steps. If each class has its own full copy of the algorithm, the shared steps are duplicated, and a change to the order must be made in every copy. With the pattern, the order and the shared steps live once in the base class, and each subclass writes only what is different.

## When to use it

Use it when you notice one of these signs:

* **Several classes have nearly the same algorithm** with a few different steps.
* **Clients should extend only some steps,** not the whole algorithm or its structure.
* **The order of the steps must be the same everywhere,** and the base class should enforce it.
* **You want to offer extension points** (hooks) in a framework or a library class.

Skip it when:

* The steps change independently of each other, or at run time. Use Strategy.
* Only one step differs and it is short. Pass a delegate (`Func<...>`) to the method instead of making subclasses.
* The algorithm has few steps and one or two variants. A plain `if` may be simpler.

## Roles

* **Abstract class** (`DataImporter`): holds the template method and the steps.
* **Template method** (`Import`): calls the steps in order. It is not `virtual`, so subclasses can't change the order.
* **Abstract step** (`Parse`): has no body. Every subclass must implement it.
* **Concrete step** (`Save`): the same for all subclasses.
* **Hook** (`IsValid`, `OnImported`): an optional step with a default body, which can be empty. A subclass may override it, but doesn't have to.
* **Concrete class** (`CsvImporter`, `JsonImporter`): implements the abstract steps and overrides the hooks it needs.
* **Client** (`Program.cs`): calls the template method, not the steps.

## Implementation steps

1. Analyze the algorithm. Mark the steps that are the same for all variants and the steps that differ.
2. Create an abstract base class. Add the template method that calls the steps in order. Don't make it `virtual`.
3. Make the steps that differ `protected abstract` (here `Parse`).
4. Put the shared steps in the base class. Make them `private` if subclasses have no reason to touch them (here `Save`).
5. Add hooks (`protected virtual`) between or after the important steps, with a default body (here `IsValid` and `OnImported`).
6. Create one subclass per variant. Implement the abstract steps and override only the hooks it needs.
7. Let the client call the template method.

## Pitfalls

* **The template method must not be overridable.** In C#, a method is not `virtual` by default, so leave it that way. If the template method itself overrides a base method, add `sealed`.
* **Too many steps.** A long list of abstract steps and hooks is hard to follow and hard to maintain. Keep the steps few.
* **LSP.** A subclass that skips a default step, or changes what a step is expected to do, can break the base class's promise. Document what each step must guarantee.
* **Required calls to the base method.** Some overrides must also call the base version, or the algorithm breaks. For example, the Dispose pattern requires an overriding `Dispose(bool)` to call `base.Dispose(disposing)`.
* **Virtual calls in the constructor.** If the base constructor calls an overridable step, that step runs before the subclass constructor, and the subclass fields are not ready (analyzer rule CA2214). Don't call steps from the constructor.
* **Fixed order.** The order is in the base class. If one variant needs a different order, the pattern doesn't fit, and you have to change the base class for everyone.
* **Inheritance.** Subclasses are tied to the base class at compile time, and a change in the base class affects all of them. If you can't accept this, use Strategy.

## Pros

* Shared code is written once in the base class, so there is less duplication.
* Clients override only some steps, so a change in another part of the algorithm affects them less.
* The base class controls the order of the steps.
* Hooks give subclasses safe extension points.

## Cons

* The skeleton can limit subclasses.
* A subclass that suppresses a default step can violate the Liskov Substitution Principle.
* The more steps the template method has, the harder it is to maintain.
* It uses inheritance, so the choice is made at compile time and can't be changed on an existing object.

## In .NET

* **`BackgroundService`.** It is an abstract class. A subclass must implement `ExecuteAsync(CancellationToken)`, which is called when the service starts. The same class has `StartAsync` and `StopAsync`, which a subclass may override, but it must call the `base` method.
* **The Dispose pattern.** The public, non-virtual `Dispose()` calls `Dispose(true)` and `GC.SuppressFinalize(this)`. The `protected virtual Dispose(bool disposing)` is the step that subclasses override.
* **`DbContext.OnModelCreating`.** A `protected internal virtual` hook. You override it in your context class to configure the model that EF Core found by convention.

## Compared with other patterns

* **Strategy**: Template Method uses inheritance and works at the class level, so it is static. Strategy uses composition and works at the object level, so it can change at run time. Strategy replaces the whole algorithm. Template Method replaces its steps.
* **Factory Method**: it is a specialization of Template Method. It can also be one step inside a larger Template Method, for example a step that creates the object the other steps use.

## JavaScript

* JavaScript has no `abstract` keyword. The base class defines the abstract step as a method that throws, such as `throw new Error('parse is not implemented')`. A subclass overrides it with `extends`.
* The template method calls the steps through `this`, so the subclass versions run. A subclass may call the base version with `super.step()`.
* Node.js streams use the pattern. A `Readable` subclass must implement `_read()`. The docs say it must not be called by application code, only by the internal `Readable` methods.
* With functions as values, you can skip the classes. Write one function that takes the steps as arguments, with defaults for the hooks. This is close to Strategy.

## TypeScript

* Use `abstract class` and `abstract` methods. The compiler refuses to create an instance of an abstract class, and refuses a concrete subclass that doesn't implement all the abstract methods.
* Mark the steps `protected`, so only the class and its subclasses can see them, and the template method is the only public entry point.
* Turn on `noImplicitOverride` in `tsconfig.json`. Then every method that overrides a base method needs the `override` keyword, so a subclass can't silently stop overriding when the base method is renamed.
