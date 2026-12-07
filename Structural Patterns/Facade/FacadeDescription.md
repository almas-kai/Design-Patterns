# Facade Design Pattern

Facade gives a simple interface to a complex set of classes (a library, a framework, a subsystem). The facade knows which classes to call, in what order, and how to pass data between them, so the client makes one call instead of many.

Example: browsing needs `Isp`, `Router`, `Cable` and `WebServer`, used in the right order with data passed between them. `InternetFacade.Browse(query)` does all of that, so the client writes one line. See `Program.cs` for both versions.

## The problem it solves

Clients that use many classes of a subsystem directly become coupled to all of them. They must know the correct order (connect first, then send), the hidden rules (`Cable` throws if the ISP is not connected), and how to wire the objects together. That code gets repeated in every client and breaks when the subsystem changes.

## Roles

* **Facade** (`InternetFacade`): provides convenient methods for the common use cases and delegates to the subsystem.
* **Subsystem classes** (`Isp`, `Router`, `Cable`, `WebServer`): do the real work. They know nothing about the facade.
* **Client** (`Program`): talks to the facade instead of the subsystem.

## Implementation steps

1. Find the common tasks clients perform with the subsystem.
2. Create a facade class with one method per task.
3. Move the orchestration (order of calls, setup, passing data) into those methods.
4. Pass the subsystem objects to the facade (dependency injection) instead of creating them inside, so they can be replaced or faked in tests.
5. Make the clients use the facade only.

## Not a wall

A facade does not hide the subsystem, it only offers a shortcut. Advanced clients can still use the subsystem classes directly. A facade should not add business logic of its own, just coordinate.

## Pros

* Clients are simple and isolated from the subsystem's complexity.
* Loose coupling: when the subsystem changes, usually only the facade changes.
* One place that knows the correct order and rules.
* Easy to test the client with a fake facade.

## Cons

* It can become a god object coupled to everything. Split it into several facades if it grows.
* It covers only the common cases, so rare cases still need the subsystem.
* One more layer to maintain.
* A static facade (static class with static state) hides the dependencies, makes testing hard and shares state globally. Prefer an instance with injected dependencies.

## In .NET

`HttpClient` is a facade over sockets, DNS, TLS and HTTP parsing. `File.ReadAllText` hides streams, encodings and disposal. `WebApplication.CreateBuilder` hides the setup of configuration, logging, DI and Kestrel.

## Compared with other patterns

* **Adapter**: makes an existing interface fit the one the client expects, usually for one object. A facade defines a new, simpler interface for a whole subsystem.
* **Mediator**: also centralizes communication, but the colleagues know the mediator and talk through it in both directions. Subsystem classes don't know the facade and the traffic goes one way.
* **Proxy**: has the same interface as one object. A facade has its own interface over many objects.
* **Abstract Factory**: can be used with a facade to hide how the subsystem objects are created.
* **Singleton**: a facade is often a single instance, and it can be if it holds no state.

## JavaScript

* A facade is usually a plain function or a small module that exports a few functions and keeps the subsystem imports private. Many SDK entry points work this way.
* Because of ES module caching, an exported object or function is naturally shared, which fits a stateless facade.

## TypeScript

* The facade's types can expose a small public surface while the subsystem types stay unexported from the module, which enforces the hiding at compile time.
