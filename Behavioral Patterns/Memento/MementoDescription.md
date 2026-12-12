# Memento

Also known as: Snapshot, Token.

Memento saves the state of an object, so the object can go back to it later. The object itself (the originator) makes the snapshot, and somebody else (the caretaker) keeps it. The snapshot is sealed: the caretaker can store it and give it back, but can't read or change what is inside. The encapsulation of the originator stays whole.

Think of a save point in a video game. The game writes everything it needs into a save file, you keep the file, and later the game loads it. You never edit the file by hand.

Example: a text editor (`TextEditor`) with a text and a cursor. A `History` saves a memento before each change, and `Undo` restores the last one. The memento is a private record (`Snapshot`) nested inside the editor, so only the editor can create it and read it. The caretaker sees only `IMemento`, which has a name. `Program.cs` types three changes, then undoes all of them and prints the text and the cursor after each undo.

## The problem it solves

You want undo, rollback, or checkpoints. To copy the state of an object from outside, you must read its fields, and many of them are private. Making them public breaks encapsulation, and then any change to the class breaks every copier. With the pattern, the object copies its own state, and nobody else needs to know the fields.

## When to use it

Use it when you notice one of these signs:

* **You need undo, redo, or "revert to the last good state"** for an object.
* **You need checkpoints,** such as a draft, a save point, or a transaction that can be cancelled.
* **The state is private,** and direct access from outside would break encapsulation.
* **The object is small enough to copy,** or can be copied in parts.

Skip it when:

* The state is large and changes often. A snapshot for every step eats the memory. Store the changes (deltas) or the inverse operations (Command) instead.
* The state is already immutable. Keeping the old value is the snapshot, and no pattern is needed.
* The object owns resources that a copy can't restore (open files, sockets, database rows). The pattern saves one object, not the world around it.

## Roles

* **Originator** (`TextEditor`): has the state. It creates a memento from the current state (`Save`) and takes its state back from one (`Restore`).
* **Memento** (`Snapshot`, seen as `IMemento`): holds the saved state. It is immutable, and only the originator can read it.
* **Caretaker** (`History`): decides when to save and when to restore, and keeps the mementos. It never looks inside.
* **Client** (`Program.cs`): edits the originator and asks the caretaker to save and undo.

## Implementation steps

1. Find the originator, and the fields that make up the state you want to restore.
2. Declare a narrow interface for the memento (`IMemento`) with only metadata, such as a name or the time of creation.
3. Declare the memento class inside the originator, as a private nested type that implements the interface. Make its data read-only (a `record` does it in one line).
4. Add a method to the originator that returns a memento filled from the current state (`Save`).
5. Add a method that takes a memento and sets the state from it (`Restore`). Check the type, and reject a memento that was not made by this originator.
6. Write the caretaker. A stack is enough for undo. Decide when to call `Save`, before each change as here.
7. If you need redo, add a second stack. Push to it on undo, and clear it when a new change is made.

## Pitfalls

* **Shallow copies.** If the state holds a list or another object and the memento keeps only the reference, a later change changes the memento too. Copy the nested data, or use immutable types.
* **Memory growth.** Every snapshot costs memory. Limit the history, drop the oldest items, or store only the differences.
* **A wide memento.** If the memento is public and has public properties, the caretaker can read and change the state, and the encapsulation is gone. Keep the type private and expose a narrow interface.
* **Foreign mementos.** A caretaker can pass a memento of another originator (or another type). `Restore` must check that, as here.
* **Saving at the wrong time.** Undo is only as good as the moments of saving. A change made without a `Save` before it can't be undone.
* **Redo is stale after a new change.** If the user undoes, then types something new, the redo stack must be cleared.
* **Outside the object.** The memento covers one object. If the originator changed other objects or resources, undo will not bring them back.
* **Persisted mementos.** A memento written to a file must be versioned, and it must be checked on load, since the data can be old or edited.

## Pros

* The state is saved and restored without breaking encapsulation.
* The originator doesn't carry the history. The caretaker does (SRP).
* The caretaker is simple, and it doesn't depend on the state fields.
* Undo and rollback come cheap for objects with small state.

## Cons

* Many snapshots use a lot of memory, and copying large state is slow.
* The caretaker must track the life of the mementos, or old ones pile up.
* Some languages have no private nested types, so the memento can't be hidden well.
* The originator must be changed whenever its fields change, because the memento mirrors them.

## In .NET

* **Records** make a good memento: they are immutable by default, and `with` makes a changed copy. A private nested `record` is the shortest form of the pattern, as in this example.
* **`IEditableObject`** (`BeginEdit`, `CancelEdit`, `EndEdit`) in `System.ComponentModel` is a memento in disguise. Data-bound objects in Windows Forms and WPF keep their old values, so edits in a form or grid can be cancelled.
* **Immutable collections** (`ImmutableList<T>` and others in `System.Collections.Immutable`) make snapshots cheap, because the old and new versions share most of their data.
* **Serialization** (`System.Text.Json`) is a common way to build a memento: write the state to a string or bytes, and read it back later. It works for deep structures, but it saves the public shape, so private fields need care.
* **Entity Framework Core** keeps the original values of a tracked entity (`Entry.OriginalValues`), which is the same idea at a larger scale. You can read them or set the current values back.
* **Editors and drawing tools** keep undo stacks, built with Memento, Command with undo, or both.

## Compared with other patterns

* **Command**: undo is also done with Command. Each command knows how to reverse itself, or it keeps a memento of the state before the change. Memento is simpler for large or messy changes, and Command uses less memory for small ones.
* **Prototype**: both copy an object. Prototype makes a new, living object. Memento makes an inert snapshot to put back into the same object.
* **Iterator**: an iterator can use a memento to save its position and return to it.
* **State**: State changes behaviour with the current state. Memento only stores and restores the data of a state.
* **Event sourcing**: instead of snapshots, keep the list of events and replay them. Snapshots are often added to it to skip the replay of a long history.

## JavaScript

* `structuredClone` makes a deep copy of the state in one call, and it handles `Date`, `Map`, `Set` and nested objects. It throws on functions, so keep functions out of the state. A JSON round trip is a weaker option, because it drops `undefined` and turns `Date` into a string.
* The spread and `Object.freeze` give an immutable snapshot of a flat object. For nested state, copy the nested parts too, or use a library like Immer.
* There are no private nested classes, so hiding the memento is by convention or by tools: `#private` fields, a closure that holds the state, or a `WeakMap` that links the memento object to the data only the originator can reach.
* Redux works on this idea. State is never changed in place, so every old state is a memento, and devtools "time travel" just moves between them.

## TypeScript

* Mark the saved fields `readonly` (and use `Readonly<T>`), so the compiler stops accidental changes.
* An opaque type hides the contents from the caretaker: export a type with only a name and a hidden brand (a `unique symbol` key), and keep the real data type private to the originator's module.
* A generic memento (`Memento<T>`) fits an originator with any kind of state, and the originator's `restore` accepts only the matching type.
* A class with `#private` fields keeps the state hidden at runtime, while the types keep it hidden at compile time.
