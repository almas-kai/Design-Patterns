# CQRS

Also known as: Command Query Responsibility Segregation.

CQRS splits an application into two sides. The **write side** takes commands, which change data and enforce the rules. The **read side** answers queries, which return data shaped for the screen and change nothing. Each side has its own model, and they can use different stores.

Example: a user registry with two databases. `CreateUserCommand` and `RenameUserCommand` go through handlers that save a full `User` to the `WriteDatabase`. `GetUserQuery` reads a flat `UserView` (a ready-to-show display name) from the `ReadDatabase`. The command handlers also update the read side after each change. See `Program.cs`: it creates a user, reads it, renames it, reads it again, and shows a command rejected by a rule.

## Background: CQS

CQRS grows out of **Command Query Separation (CQS)**, a rule by Bertrand Meyer for single methods: a method either changes state and returns nothing (a command), or returns data and changes nothing (a query), and never both. For example, `Balance` is a query, `Deposit` is a command, and a getter that quietly updates something breaks the rule.

CQS is a coding principle for methods. CQRS takes the same idea up to the architecture: commands and queries get separate models, handlers, and maybe databases.

The two differ in strictness. In strict CQS, a command returns nothing. In CQRS, a command may return something small, like the new ID that `CreateUserCommand` returns. Splitting the two is not always possible: `Stack.Pop` and `Interlocked.Increment` change state and return a value on purpose, to stay atomic.

## The problem it solves

Reads and writes want different things. Writes need rules, validation, and consistency, so the model is full of behavior. Reads need speed and a shape that fits the screen: joins, totals, flat lists. One model for both ends up bad at both: entities with extra properties just for display, queries that load whole object graphs, and read-heavy pages slowed by write-time locking. With CQRS, each side is shaped for its own job, and each can be changed, scaled, or stored separately.

## When to use it

Use it when you notice one of these signs:

* **Reads and writes have very different shapes.** Screens show data from many entities, while a write touches one.
* **The read load is much higher than the write load,** and you want to scale or cache the read side alone.
* **Writes have complex rules,** and you don't want display concerns in that model.
* **You want different stores** for each side, such as a relational database for writes and a document store or search index for reads.
* **You already use events** or plan event sourcing. Events are the natural link between the sides.

Skip it when:

* It is a simple CRUD application. One model and one store are shorter and easier to read.
* The team can't accept stale reads. With separate stores, the read side is updated a moment later.
* Reads and writes have almost the same shape. Two models would just be copies.

A rule of thumb: if one model keeps getting bent to serve both reads and writes, split it. Otherwise, don't.

## Roles

* **Command** (`CreateUserCommand`, `RenameUserCommand`): an immutable record that says what the user wants to happen. It is named by intent, so `CreateUser`, not `SaveUser`.
* **Command handler** (`CreateUserCommandHandler`, `RenameUserCommandHandler`): checks the rules, saves to the write side, and updates the read side.
* **Write model** (`User`, `WriteDatabase`): the full data, as the business keeps it.
* **Read model** (`UserView`, `ReadDatabase`): a flat shape made for display, with no rules.
* **Query** (`GetUserQuery`) and **query handler** (`GetUserQueryHandler`): ask the read model, and never change anything.

## Implementation steps

1. Define a handler interface for commands and one for queries. A handler does one command or one query.
2. Define the write model and its database. Only commands use them.
3. Define the read model as a flat DTO and its database. Only queries read from it.
4. Write a command handler for each command. It checks the rules, saves to the write side, and updates the read side.
5. Write a query handler for each query. It reads only from the read side.
6. In the client, create a command and call `Handle`. To read, create a query and call `Handle`.

## Commands and queries

**Commands**:

* Should always represent intent (for example, `CreateOrder`, not `SaveOrder`).
* May or may not return data. A small result, such as a new ID, is fine. A command should not return query-shaped data.
* Can fail. The rules are checked here, and the handler throws if one is broken.

**Queries**:

* Never mutate state.
* Return DTOs optimized for reads.
* Can bypass domain models entirely.

## Pitfalls

* **Eventual consistency.** This example updates both sides in the handler, so the read side is always current. With separate stores that are updated by events or a background job, the read side lags behind. The UI must cope, for example by showing the result from the command, or by waiting.
* **Two writes can fail halfway.** If the write side is saved and the read update fails, the sides drift apart. Real systems use events with retries, and need a way to rebuild the read model.
* **Queries that change state.** A query handler that also updates something breaks the idea and CQS. Keep them read-only.
* **Rules on the read side.** The read model has no checks. A rule that exists only in the query layer is easy to bypass.
* **Too much machinery.** Two models and two stores for a simple CRUD application is a cost with no gain.
* **Commands that return a lot.** If a command returns the full read model, the sides are mixed again.
* **Calling it CQRS when only the code is split.** Two handler classes over one store is a good practice, but only a first step. The pattern's value is in the separate models.

## Pros

* Each side is shaped for its job (SRP): rules on the write side, speed and shape on the read side.
* The sides can be scaled, cached, and stored separately.
* Read models can be added or changed without touching the write model, for example a new screen.
* Commands are named by intent, so the code reads like the business.
* Fits event-driven systems and event sourcing.

## Cons

* More classes, more moving parts, and more to keep in sync.
* Eventual consistency makes the user interface and the tests harder.
* Needs a way to rebuild or repair the read model.
* Not worth it for simple CRUD.

## In .NET

* **MediatR** and similar libraries give a mediator that finds a handler by the command or query type, so the client doesn't create handlers by hand. The handler interfaces here have the same shape. Check the license of the version you pick.
* **EF Core** is common on the write side. For reads, a separate `DbContext` with `AsNoTracking`, or Dapper with plain SQL, is simpler and faster.
* **Marten** and **EventStoreDB** store events and build read models from them, which is CQRS with event sourcing.
* **Message brokers** (Azure Service Bus, RabbitMQ, MassTransit, Wolverine) carry events from the write side to the read side when they run as separate services.
* Records fit commands, queries, and DTOs well, since they are immutable and compare by value.
* This example calls handlers directly. In an ASP.NET Core application, handlers are usually registered in the DI container and called from controllers or minimal API endpoints.

## Compared with other patterns

* **CQS**: the same split, but for a single method. CQRS applies it to whole models (see the background above).
* **Command** (GoF): turns a request into an object that can be run later or undone. A CQRS command is the same idea of a request object, but it has one handler and no `Execute` on itself.
* **Mediator**: a central object that routes requests to handlers. It is often used to send commands and queries, but CQRS does not require it.
* **Repository**: hides the store. In CQRS, the write side often has repositories, while the read side queries directly.
* **Observer**: when events carry changes to the read side, the read side is a subscriber.
* **Result** (see `../Result`): a way for a command to report failure without throwing.
* **Event sourcing**: a different pattern that stores events as the write model. It fits CQRS well, but each can be used without the other.

## JavaScript

* Commands can be plain objects with a `type` field, with handlers kept in a `Map` keyed by that type.
* Redux is close to CQRS: actions are commands, reducers are the write side, and selectors are the read side.
* Nothing forces a query to be read-only, so `Object.freeze` or immutable libraries help protect the read model.
* In Node, `EventEmitter` is a simple event bus for carrying changes to the read side.

## TypeScript

* A discriminated union of commands (`type Command = { type: "create", ... } | { type: "rename", ... }`) lets one function handle every command with a checked `switch`.
* Generic handler types such as `Handler<TCommand, TResult>` map a command to its result type.
* `readonly` properties and `ReadonlyArray<T>` protect DTOs on the read side.
