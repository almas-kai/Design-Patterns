# Ambient Context Pattern

The Ambient Context pattern gives code a global point of access to something "ambient" (the current time, the current user, the current culture), so you don't have to pass it through every constructor or method. The context has a sensible default, and it can be replaced.

Examples from .NET: `CultureInfo.CurrentCulture`, `Thread.CurrentPrincipal`, `HttpContext.Current` (old ASP.NET).

## When to use it

* When the dependency is a true cross-cutting concern (time, logging, the current user) that would otherwise pollute almost every signature.
* When you need to replace it for a limited scope, e.g. fix the time in a test.

## Implementation details

1. Define an abstraction for the context (`IClock`).
2. Provide a default implementation (`SystemClock`) and alternative ones (`FixedClock`).
3. Create a `static` class (`ClockContext`) with a `Current` property. It returns the override if there is one, otherwise the default.
4. Provide a way to replace the context for a limited scope. Here `Use` returns an `IDisposable`, so a `using` block restores the previous clock when it ends.
5. Consumers (`Invoice`) read `ClockContext.Current` instead of getting the clock injected.

The override is stored in `AsyncLocal<T>`, so it is scoped to the current async flow, and parallel code or tests don't affect each other. A plain `static` field would be shared by everyone.

## Compared to Singleton

* **Goal:** Singleton enforces a single instance. Ambient Context provides convenient global access, and doesn't care how many instances exist.
* **Replaceability:** it is designed to be swapped (a default plus an override). A Singleton is usually fixed.
* **Scope:** it can be scoped per thread or per async flow. A Singleton is process-wide.

## Drawbacks

* It's a hidden dependency: you can't see from a constructor that the class uses it.
* It's global state, so tests can leak into each other if the override isn't restored.
* With per-thread or `AsyncLocal` scope, the value can silently differ depending on where the code runs.
* In modern .NET prefer constructor injection (e.g. `TimeProvider`, `ILogger`). Use Ambient Context only when injecting would be too noisy.

## JavaScript

* In Node.js the counterpart of `AsyncLocal` is `AsyncLocalStorage` from `node:async_hooks`: `run(store, callback)` sets the value, and `getStore()` reads it anywhere in the same async flow.
* Browsers have no built-in equivalent yet (the AsyncContext proposal is meant to add one).

## TypeScript

* `AsyncLocalStorage<Store>` is generic, so `getStore()` returns `Store | undefined`, and the compiler makes you handle the missing-context case.
