# Specification Design Pattern

Specification puts a business rule into its own object. The object answers one question: "does this candidate satisfy the rule?" (`IsSatisfiedBy`). Small rules can then be combined with `And`, `Or` and `Not` into bigger ones, reused in many places, and tested alone.

Example: `InStockSpecification`, `InCategorySpecification("Electronics")` and `PriceBelowSpecification(100)` are combined as `electronics.And(cheap).And(inStock)` to find cheap, available electronics.

## The problem it solves

Without it, rules are repeated as ad hoc `if`s and `Where` conditions in many places, or the repository grows a method for every combination (`GetCheapElectronicsInStock`, ...). The rules are duplicated, hard to name, and hard to combine.

## Roles

* **Specification** (`Specification<T>`): the contract, `IsSatisfiedBy(T)`. In this example it is an abstract class so that `And`, `Or` and `Not` are available on every specification.
* **Simple specifications** (`InStockSpecification`, `InCategorySpecification`, `PriceBelowSpecification`): one rule each. They can take parameters.
* **Composite specifications** (`AndSpecification`, `OrSpecification`, `NotSpecification`): built from other specifications, so rules can be nested to any depth.
* **Consumer**: whatever applies the rule. Often a repository or a plain LINQ `Where(spec.IsSatisfiedBy)`.

## Implementation steps

1. Define the contract for a specification of `T`.
2. Implement it for each simple rule.
3. Add the composite specifications (And, Or, Not), and combinator methods to read them fluently.
4. Pass specifications to the code that needs them (filtering, validation, repository queries).

## One rule, several uses

A good specification serves several purposes with the same code:

1. **Selection** (filtering): `products.Where(spec.IsSatisfiedBy)`.
2. **Validation**: `spec.IsSatisfiedBy(product)` on a single object (can it be ordered?).
3. **Construction** (rarely): describing what a new object must look like.

## In-memory vs database

`IsSatisfiedBy` runs in memory, so using it on a database query means loading all the rows first. With EF Core, expose an `Expression<Func<T, bool>>` instead (as the Repository pattern often does), so the rule is translated to SQL. The cost is that expression trees are harder to combine and compose than plain methods.

## Pros

* Rules are reusable, named, and testable in isolation.
* Rules are composable, so new requirements are mostly new combinations.
* SRP and OCP: business rules leave the entities and services, and a new rule is a new class.
* Works well with the Repository pattern: one `Find(specification)` instead of many specific methods.

## Cons

* Overkill for simple projects or one-off conditions.
* Complex rules create many small classes.
* In-memory specifications can't be translated to SQL (see above).

## Compared with other patterns

* **Composite**: the composite specifications (And, Or, Not) are a Composite tree of rules.
* **Strategy**: a specification is similar to a strategy that returns a boolean, but its purpose is to describe and combine rules.
* **Repository**: the repository is the natural consumer.

## JavaScript

* A specification is just a predicate function: `(product) => product.stock > 0`.
* `and`, `or` and `not` are small higher-order functions that take predicates and return a new predicate, and the result goes straight into `Array.filter`.
* A class hierarchy is only needed if you want rules with names, state or extra metadata.

## TypeScript

* `type Spec<T> = (candidate: T) => boolean`, with generic `and<T>`, `or<T>`, `not<T>` combinators, keeps rules fully typed.
* A type-guard specification (`(c): c is Premium`) also narrows the type inside the `if` that uses it.
