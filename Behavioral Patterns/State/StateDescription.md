# State Pattern

Also known as: Objects for States.

State lets an object change its behavior when its internal state changes. Each state is its own class, and the object (the context) forwards requests to the class of its current state. From outside, it looks as if the object changed its class.

Example: a `Radio` can be off, on, or playing music. `OffState`, `OnState` and `PlayingState` each implement `IRadioState` (`TurnOn`, `TurnOff`, `Play`). `Radio` holds the current state and forwards every call to it. The same call does different things: `Play` in `OffState` refuses, in `OnState` starts the music and moves to `PlayingState`, and in `PlayingState` says it is already playing. `Program.cs` calls the methods in all three states and prints the result.

States and transitions in the example:

* Off: `TurnOn` goes to On. `TurnOff` and `Play` are refused.
* On: `Play` goes to Playing. `TurnOff` goes to Off. `TurnOn` is refused.
* Playing: `TurnOff` goes to Off. `TurnOn` and `Play` are refused.

## The problem it solves

An object behaves differently depending on its state, and the state changes at run time. The easy way is a field (often an enum) plus `if` or `switch` in every method: "if off, do this, else if on, do that". With a few states it is fine. As states and methods grow, every method gets the same big conditional, the rules for one state are spread over all the methods, and adding a state means editing all of them. With the pattern, each state's rules live in one class. A new state is a new class, and `Radio` stays the same.

## When to use it

Use it when you notice one of these signs:

* **An object's behavior depends on its state,** and the state changes at run time.
* **The same `switch` or `if` chain on the state is repeated** in many methods.
* **The states have clear rules** about which actions are allowed and which state comes next (a state machine).
* **You expect more states** later.

Skip it when:

* There are two or three states that rarely change. An enum with a `switch` is shorter and easier to read.
* The state only changes a value, not the behavior.
* The transitions are better as data (a table), for example when they are loaded from a file or edited by users. Use a state machine library or a table.

## Roles

* **Context** (`Radio`): holds the current state, forwards requests to it, and has a method to switch the state.
* **State interface** (`IRadioState`): the requests the context can get. Every state implements all of them.
* **Concrete state** (`OffState`, `OnState`, `PlayingState`): the behavior for one state. It also decides which state comes next.
* **Client** (`Program.cs`): creates the context and calls it. It doesn't see the states.

## Implementation steps

1. Find the context: the class whose behavior depends on its state.
2. List the states, the requests, and which request moves to which state. Draw it on paper first.
3. Declare the state interface with one method per request. Pass the context in as a parameter (as here), or give each state a reference to the context in its constructor.
4. Write one class per state. In each method, do the work for this state and, if needed, call `TransitionTo` on the context with the next state.
5. In the context, add a field for the current state and set the first state (the field initializer here).
6. Add `TransitionTo` to the context.
7. Make each context method forward to the current state.

## Pitfalls

* **Too many classes for too little.** Three states and three methods already give nine methods. Check that an enum with a `switch` wouldn't do.
* **The whole picture is spread out.** The transitions are inside the state classes, so the full state diagram is not in one place. Keep the diagram (like the list above) in the description or a comment.
* **States know each other.** Each state creates the next one, so states are coupled. It is acceptable, but a new state can mean changes in the states that lead to it.
* **Repeated code in states.** Every state must handle every request, even to say "not allowed". With many requests, add a base class with the default behavior (ignore or throw), and override only what a state supports.
* **What to do with an invalid request.** Ignore it, report it, or throw. Choose one rule and use it in all states. The example prints a message.
* **Using the old state after a transition.** After `TransitionTo`, the state that called it is no longer the current one. Don't do more work that depends on it. Make the transition the last step.
* **Who owns the state objects.** The example creates a new state object per transition, which is simple and cheap. A state that holds no data (as here) can be shared and reused. A state that holds data for one context must not be shared, so keep the data in the context.
* **Saving the object.** A state object is hard to save to a database or a file. Save an enum or a name, and rebuild the state object when loading.
* **Threads.** Two threads can change the state at the same time. Lock around the call and the transition.

## Pros

* Each state's behavior is in one class (Single Responsibility).
* New states don't change the context or the other states' methods (Open/Closed), though the states that lead to the new one change.
* The big state conditionals disappear.
* Transitions are explicit, and an illegal action is handled in the state that forbids it.

## Cons

* More classes and more files, even for a simple object.
* Transitions are spread across the states, so the whole flow is harder to see.
* The states are coupled to each other through the transitions.
* Overkill when there are few states or they rarely change.

## In .NET

* **No built-in pattern,** but the compiler uses state machines for you. `async`/`await` methods and iterators (`yield return`) are compiled into state machines, where a hidden field holds the current step.
* **Enum plus `switch` expression.** The usual light alternative in C#: `state switch { ... }`, or `(state, trigger) switch { ... }` for transitions. Use it for small machines.
* **Libraries.** The `Stateless` NuGet package builds state machines from a fluent configuration, with guards and entry/exit actions, instead of one class per state. It is third-party.
* **Visual states in UI.** `VisualStateManager` (WPF, WinUI, MAUI) switches a control between named states such as `Normal`, `PointerOver` (`MouseOver` in WPF) and `Disabled`. It applies different property values per state, not different classes.
* **Framework types with state.** Many types keep the state in an enum and check it inside their methods. For example, `DbConnection` has a `State` (`ConnectionState`), and calling `Open` on an open `SqlConnection` throws `InvalidOperationException`. This is the "enum plus checks" style, not the pattern.
* **Dependency injection.** State classes that hold no data can be registered as singletons and passed in, instead of being created with `new`.

## Compared with other patterns

* **Strategy**: the structure is the same: a context forwards work to a replaceable object. The difference is intent. A strategy is chosen by the client, and strategies usually don't know each other. States are switched by the states or the context as the object lives, and they often know the next state. State can be seen as a Strategy that replaces itself.
* **Flyweight and Singleton**: state objects that hold no data can be shared (Flyweight), and often are single instances.
* **Observer**: the context can notify observers when its state changes.
* **Memento**: save the state before a change, to go back to it later (undo).
* **Command**: whether a command is allowed often depends on the state. The state can decide if it runs.
* **Template Method**: a base class for states can use it to give the default behavior, and let each state override the steps.

## JavaScript

* No interfaces are needed. A state can be an object with the same method names, and the context holds the current one. A class per state works too.
* A common light form is a `const` object per state, or a string like `'off'` with a `switch`.
* Promises are a built-in state machine: `pending`, then `fulfilled` or `rejected`, and once settled they never change.
* In React, `useReducer` is the state-machine idea: `reducer(state, action)` returns the next state. XState is a popular library for state machines and statecharts.

## TypeScript

* A discriminated union models states: `type Radio = { kind: 'off' } | { kind: 'on' } | { kind: 'playing'; station: string }`. Data that exists only in one state (like `station`) can only be read after checking `kind`.
* A `switch` on `kind` with a `never` check in the `default` branch makes the compiler fail when you add a state and forget to handle it.
* Typed transitions (a function that takes `Off` and returns `On`) stop illegal calls at compile time. This is the "typestate" idea.
* XState has TypeScript types, so events and states are checked.
