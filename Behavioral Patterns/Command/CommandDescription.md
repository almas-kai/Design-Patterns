# Command

Also known as: Action, Transaction.

Command turns a request into an object. The object holds everything needed to do the work: what to call, on which receiver, and with which arguments. Because the request is now a value, it can be passed around, stored, queued, run later, logged, and undone. The code that triggers the request doesn't need to know how it is carried out.

Example: a robot that moves and turns. `MoveCommand` and `TurnCommand` call the `Robot` (the receiver), and each knows how to undo itself. `MacroCommand` is a command made of other commands. `RobotController` (the invoker) runs commands and keeps the history for undo and redo. See `Program.cs`: it runs commands, queues two and runs them later, runs a macro, undoes and redoes, and shows that a new command ends the redo line.

## The problem it solves

Without the pattern, whoever triggers an action calls the receiver directly: a button calls `robot.Move(3)`. The caller is tied to the receiver, a request can't be stored or delayed, and undo has to be written separately for every place that triggers an action. With the pattern, the caller works with one interface (`Execute`, `Undo`) and the request is an object that can be kept in a list.

## When to use it

Use it when you notice one of these signs:

* **You need undo and redo.** A history of command objects is the usual way to do it.
* **A request must be queued, scheduled, or sent elsewhere.** A command object can wait in a queue, run on another thread, or travel over the network.
* **The sender should not know the receiver.** Buttons, menu items, and keyboard shortcuts can all trigger the same command.
* **Operations should be logged or replayed,** for example to save a session, or to repeat actions after a crash.
* **Simple operations are combined into bigger ones** (macros), or several operations must succeed or fail together.

Skip it when:

* The caller can just call the method, and nothing is queued, logged, or undone. A command class would be a wrapper around one call.
* A delegate is enough. If you only need "do this later", pass an `Action`. A class makes sense when the command needs undo, data to inspect, or a name.
* You need to choose between ways to do the same job. That is Strategy, which swaps an algorithm. A command is one request, not one way of working.

A rule of thumb: if you need to do something to the request itself (store it, delay it, reverse it, log it), make it an object.

## Roles

* **Command** (`ICommand`): the interface. It declares `Execute` and, if needed, `Undo`.
* **Concrete commands** (`MoveCommand`, `TurnCommand`, `MacroCommand`): each holds a receiver and the data for one request (such as the distance), and calls the receiver when executed.
* **Receiver** (`Robot`): does the real work. It knows nothing about commands.
* **Invoker** (`RobotController`): runs commands and keeps the history. It knows only the `ICommand` interface.
* **Client** (`Program.cs`): creates the receiver and the commands, and gives them to the invoker.

## Implementation steps

1. Define the command interface with `Execute`. Add `Undo` if the commands should be reversible.
2. Write the receiver with the real operations.
3. Write one concrete command per request. It gets the receiver and the request's data in its constructor, and calls the receiver in `Execute`.
4. Write `Undo` in each command, as the opposite action or by restoring a saved state (see the pitfalls).
5. Write the invoker. It runs a command, then puts it on an undo stack. Undo pops the stack and moves the command to a redo stack.
6. In the client, create the commands and give them to the invoker.

## Undo: two ways

* **Inverse action:** the command does the opposite operation. `MoveCommand` moves by `-distance`, and `TurnCommand` turns the other way. This is simple and keeps no extra data, but it works only when the operation can be reversed exactly.
* **Saved state:** the command saves the receiver's state before it runs, and puts it back on undo. It works for any operation, even one that destroys data (deleting text), but costs memory. A snapshot object for this is the Memento pattern.

## Pitfalls

* **An inverse that is not exact.** Moving into a wall may stop the robot early, and then moving back goes too far. If the operation can fail or be clamped, save the state instead.
* **Undo order matters.** Commands must be undone in reverse order, which a stack does naturally. `MacroCommand` undoes its steps in reverse.
* **Redo must be cleared after a new command.** The old redo line no longer matches the state. `RobotController.Run` clears it.
* **A failed command in the history.** If `Execute` throws and the command is already in the history, undo will reverse something that never happened. The invoker here runs the command first and adds it to the history only after it succeeds.
* **Commands that share mutable state.** A command run twice, or kept in a queue for a long time, can see a receiver that changed in between. Commands in this example keep only immutable data.
* **Too many tiny classes.** One class for each button or each call quickly grows. If there is no undo and no queue, use a delegate.
* **A command with logic.** The command should only forward to the receiver. If the rules live in the command, the receiver becomes empty and the commands depend on each other.

## Pros

* The sender is separated from the receiver (SRP).
* New commands are added without changing the invoker (OCP).
* Undo and redo come from keeping a history.
* Requests can be queued, delayed, logged, sent, and replayed.
* Simple commands can be composed into bigger ones (`MacroCommand`).
* The same command can be used by many triggers: a button, a menu item, a shortcut.

## Cons

* More classes between the caller and the work, so the code is longer and harder to follow.
* Every command that supports undo needs a correct `Undo`, which can be hard to write.
* The history uses memory, and long histories need a limit.
* For a single direct call, it is more code than it is worth.

## In .NET

* **`ICommand` in WPF, MAUI, and Avalonia** is this pattern for buttons and menus: `Execute` and `CanExecute`. It has no `Undo`. `RelayCommand` or `DelegateCommand` (from MVVM libraries) wrap a delegate, so you don't need one class per command.
* **`Action` and `Func<T>` delegates** are small commands. A `Queue<Action>` is a command queue, and `Task` and `ThreadPool.QueueUserWorkItem` take a delegate to run later.
* **MediatR requests** and similar libraries are commands with handlers, often in CQRS (see `../../Other Patterns/CQRS`). There the command has a separate handler, not an `Execute` on itself.
* **Background job libraries** (Hangfire, Quartz.NET) store a command, with its arguments, to run later.
* **Records** fit commands that are pure data, since they are immutable and compare by value.
* This example uses classes with `Execute` and `Undo`. For a simple case without undo, a delegate gives the same result with less code.

## Compared with other patterns

* **Strategy**: also puts behavior in an object, but a strategy is one way of doing a job and is swapped. A command is one request and is stored or undone.
* **Memento**: saves the state of an object. It is often used with Command to implement undo by saved state.
* **Chain of Responsibility**: a command can be the request that travels along the chain.
* **Composite**: a macro command is a composite of commands, and the invoker treats it as one.
* **Observer**: tells many subscribers about something that happened. A command is a request sent to one receiver.
* **Mediator**: connects participants through a center. It often sends commands, but a command is the message, not the center.
* **CQRS** (see `../../Other Patterns/CQRS`): its commands are named by intent, like here, but each has a separate handler and can't be undone.
* **Prototype**: a command can be copied to be run again, for example when repeating the last action.

## JavaScript

* A command can be a plain object with `execute` and `undo` functions, built by a factory function that closes over the receiver and the data. No class is needed.
* A bare function is a command with no undo. A function that returns an `undo` function is a simple way to keep both together.
* Redux actions are commands as data. A reducer is the receiver, and replaying the actions rebuilds the state.
* In the browser, `CustomEvent` and `addEventListener` carry a request from a trigger to a handler. For text editing, `document.execCommand` is the old, deprecated example of a named command.
* Async commands must `await` in both `execute` and `undo`. The invoker should wait for one command to finish before it runs the next.

## TypeScript

* An `interface Command { execute(): void; undo(): void }` is checked at compile time. Commands as plain objects, closures, or classes all fit it.
* A discriminated union of command data (`{ type: "move"; distance: number } | { type: "turn"; direction: "left" | "right" }`) lets one function run every command with a checked `switch`, and makes the history easy to store as JSON.
* `Readonly<T>` and `readonly` fields keep the command's data from changing after it is created.
* Generic commands (`Command<TResult>`) can carry the result type of `execute`.
