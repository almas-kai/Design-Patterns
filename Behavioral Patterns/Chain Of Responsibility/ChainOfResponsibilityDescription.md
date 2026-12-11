# Chain Of Responsibility

Also known as: Chain of Command, Pipeline (in its middleware form).

Chain of Responsibility passes a request along a line of handlers. Each handler looks at the request and either deals with it, stopping the chain, or passes it to the next handler. The sender knows only the first handler. It does not know which handler will answer, or whether any will.

Example: a small request pipeline. `AuthenticationHandler` rejects guests, `PathHandler` rejects unknown paths, and `MethodHandler` does the work for `GET` and `POST`. The client builds `authentication.SetNext(new PathHandler()).SetNext(new MethodHandler())` and calls `Handle` on the first handler. See `Program.cs`: it shows a handled request, three rejections, and a request that reaches the end of the chain with no answer.

## The problem it solves

Without the pattern, one method checks everything in a row: is the user allowed, is the path valid, which method is it, and so on. It grows with every new rule, the rules can't be reused or reordered, and the sender is tied to all of them. With the pattern, each rule is its own class, and the order is data that the client sets.

## When to use it

Use it when you notice one of these signs:

* **Several steps can answer or reject the same request.** Validation, authentication, authorization, caching, and the real work all look at one request in turn.
* **The set of steps or their order changes.** Rules are added, removed, or reordered per environment, per user, or at runtime.
* **The sender should not know who handles the request.** It just hands the request over.
* **A big `if` / `else if` chain keeps growing,** and each branch is an independent rule.
* **Handlers should be reusable** in different combinations.

Skip it when:

* There are two or three fixed checks. A plain method is shorter and easier to read.
* Every step must run and all of them take part, with no early exit. That is a pipeline or a list of steps, and the decision to stop is not needed.
* The handler is known in advance. A direct call or a dictionary lookup is simpler than walking a chain.
* You need every listener to be told about an event. That is Observer.

A rule of thumb: if you can name each rule on its own, and the order matters, a chain fits.

## Roles

* **Handler** (`Handler`): the base class. It holds the link to the next handler and does the forwarding in `Handle`. It declares `Process`, which concrete handlers implement.
* **Concrete handlers** (`AuthenticationHandler`, `PathHandler`, `MethodHandler`): each makes one decision. It returns a `Response` to stop the chain or `null` to pass the request on.
* **Request** (`Request`): an immutable record that travels along the chain.
* **Response** (`Response`): says what happened (`Handled`, `Rejected`, or `Unhandled`) and which handler decided.
* **Client** (`Program.cs`): builds the chain and sends requests to its first handler.

## Implementation steps

1. Define the handler base class with a link to the next handler, a `SetNext` method that returns the next handler, and a public `Handle` method.
2. Make `Handle` call an abstract `Process` method. If it returns a response, return that. If it returns `null`, call the next handler, and if there is none, return a clear "unhandled" response.
3. Implement one concrete handler per rule.
4. Make the request immutable, so a handler can't change what the next one sees.
5. In the client, link the handlers in the order they should run, and keep only the first one.

## Two variants

* **Classic:** the first handler that can handle the request does it, and the chain stops. Others never see it. `MethodHandler` is the end of this kind of chain.
* **Pipeline (middleware):** most handlers do a bit of work and pass the request on, and any of them may stop it. `AuthenticationHandler` and `PathHandler` work this way. ASP.NET Core middleware is the best known example.

This example has both: the first two handlers are middleware, and the last one is a classic handler. The code is the same for both, because the only difference is whether `Process` returns `null`.

## Pitfalls

* **A request can fall off the end.** Nothing handles a `DELETE` here. The chain returns `Response.Unhandled`, so the client can tell. Without it, the failure is silent.
* **Order matters.** Authentication before the path check means guests learn nothing about which paths exist. The reverse order leaks that. The last demo line shows what happens when a handler is left out.
* **Handlers must not depend on each other.** If `MethodHandler` assumes that `AuthenticationHandler` ran first, the chain is brittle. Each handler should rely only on the request it receives. If a later handler needs a fact (who the user is), put it on the request when it is created.
* **A cycle never ends.** If a handler is linked back to an earlier one, `Handle` recurses forever. Build the chain in one place.
* **A long chain is hard to debug.** It is not obvious which handler decided. `HandledBy` in the response gives the answer.
* **Mutable requests cause surprises.** A handler that changes the request changes it for all that follow.
* **Do not mix the responsibilities.** A handler that both decides and does the work is two handlers.

## Pros

* One class per rule (SRP), and new handlers are added without changing the existing ones (OCP).
* The sender is separated from the receivers.
* The order is chosen by the client and can be changed at runtime.
* Handlers are reusable in different chains.

## Cons

* A request can reach the end of the chain without being handled, so the end of the chain needs a defined answer.
* Hard to see the whole flow in one place, and harder to debug than a single method.
* A small cost for every handler a request passes through.
* Not good for a few fixed rules, where it only adds classes.

## In .NET

* **ASP.NET Core middleware** is this pattern: each `app.Use(async (context, next) => ...)` does its work and either calls `next()` or ends the request.
* `DelegatingHandler` in `HttpClient` builds a chain around the HTTP call. Each handler calls `base.SendAsync` to pass the request on.
* MediatR pipeline behaviors and MVC filters follow the same shape.
* Events that bubble up the control tree in WPF and WinForms are a chain through parents.
* `try` / `catch` blocks work like a chain: the first `catch` that matches handles the exception, and the others are skipped.
* This example uses classes. In ASP.NET Core, a handler is a delegate that takes the next delegate, and the chain is built by wrapping them.

## Compared with other patterns

* **Decorator**: also a wrapper with the same interface, but it always calls the wrapped object and adds behavior around it. A chain handler may stop the request, and there are no results to combine.
* **Command**: turns a request into an object. A chain handles that object, so they are often used together.
* **Observer**: tells every subscriber. A chain stops at the handler that takes responsibility.
* **Mediator**: connects participants through one central object. A chain connects them in a line, with one direction.
* **Composite**: a request can go from a child to its parent, which is a chain along the tree.
* **Proxy**: a protection proxy (see `../../Structural Patterns/Proxies/Proxy`) is one fixed check in front of an object. A chain is a list of such checks that can change.
* **Specification**: combines rules into one yes or no. A chain gives each rule the right to answer with a response, not only a boolean.

## JavaScript

* Express and Koa middleware is the same idea: `(req, res, next) => ...`, where the handler either responds or calls `next()`.
* Handlers can be plain functions in an array. `reduceRight` can compose them into one function, with the last handler at the end.
* DOM events bubble from the target up through its parents, and `stopPropagation()` stops the chain.
* An async handler must `await next()` if it needs to run code after the rest of the chain.
* `next` can be called twice by mistake, or never. Both are common bugs.

## TypeScript

* A type such as `type Handler = (request: Request, next: () => Response) => Response` describes a handler as a function, with no class needed.
* A union type for the response (`{ status: "handled" } | { status: "rejected" } | { status: "unhandled" }`) makes the client handle every outcome.
