# Iterator

Also known as: Cursor.

Iterator gives a way to visit the items of a collection one by one without showing how the collection is built. The walking is moved out of the collection into a separate object, the iterator, which keeps its own position. The client asks for the next item and doesn't care whether the items sit in a list, a tree, or a database.

Example: books on a `Shelf` (a list) and in a `BookTree` (a binary search tree ordered by title). Both give an `IIterator<Book>`, and the same `Print` method in `Program.cs` works with all of them. The shelf offers two iterators (front to back and back to front), and the tree walks in alphabetical order. The example also shows two iterators with separate positions on one shelf, and the errors for `Current` before `MoveNext` and for changing the shelf during iteration.

## The problem it solves

Without the pattern, the client walks the collection itself, so it must know the structure: an index loop for a list, a stack and a loop for a tree. Every new collection type means new client code, and every new way of walking (reverse, filtered, sorted) means a new method in the collection. With the pattern, the traversal lives in an iterator class, the collection only creates it, and the client uses one small interface.

## When to use it

Use it when you notice one of these signs:

* **The collection has a complex structure** (a tree, a graph, a linked structure) and you want to hide it from the client.
* **The same collection needs more than one way to be walked:** forward, backward, sorted, filtered.
* **Client code should work with different collection types** through one interface.
* **Several walks over one collection must run at the same time,** each with its own position.
* **The sequence is lazy or endless** (generated numbers, pages from a server), so it can't be loaded into a list first.

Skip it when:

* The collection is a plain list or array and a `foreach` is enough. The language already has the pattern.
* You write the iterator by hand in C#. `yield return` builds the same state machine for you (see the .NET section).

## Roles

* **Iterator** (`IIterator<T>`): the interface for walking. It declares `Current` and `MoveNext`.
* **Concrete iterators** (`ShelfIterator`, `InOrderIterator`): implement the walk for one structure and keep the position.
* **Iterable** (`IIterable<T>`): the interface of a collection that can create an iterator.
* **Concrete collections** (`Shelf`, `BookTree`): store the items and create their iterators.
* **Client** (`Program.cs`): uses only `IIterator<T>` (and `IIterable<T>`).

## Implementation steps

1. Define the iterator interface: `Current` and `MoveNext`.
2. Define the collection interface with a method that creates an iterator.
3. Write a concrete iterator for each structure. It gets the collection (or its root) and keeps the position.
4. In the collection, create the iterator in `CreateIterator`. If there are several ways to walk, add one method for each.
5. In the client, use only the interfaces.

## Internal and external iterators

* **External** (this example, and `foreach`): the client controls the walk and calls `MoveNext` itself. It can stop early, skip, or walk two collections side by side.
* **Internal** (`ForEach(action)`): the collection controls the walk and calls the client's function for each item. It is shorter, but the client can't pause or step.

## Pitfalls

* **Changing the collection during iteration.** The iterator's position may stop making sense. `Shelf` saves a version number when the iterator is created and throws if it has changed, as `List<T>` does. `BookTree` skips this check to stay short.
* **`Current` in a wrong state.** Before the first `MoveNext` or after the end, `Current` has no item. The iterators here throw `InvalidOperationException`.
* **Shared position.** If the collection itself keeps the position (a `Reset` and a cursor field on the collection), two walks break each other. The position belongs in the iterator.
* **Iterator that outlives its collection or data.** A lazy iterator over a database connection or a file must be disposed (`IDisposable`), or it keeps the resource open.
* **Deferred execution.** A lazy sequence runs when it is walked, not when it is created. If the data changes in between, the result changes too, and a throwing step fails later than expected.
* **Walking twice.** Some sequences (a network stream, a generator with side effects) can be walked only once. Document it, or copy the items into a list first.
* **Thread safety.** An iterator over a collection that another thread changes is not safe. Use a snapshot or a thread-safe collection.

## Pros

* The collection's structure is hidden from the client.
* New collection types and new ways of walking are added without changing the client (OCP).
* Walking code is separated from the storage code (SRP).
* Several iterators can walk the same collection at once.
* Walking can be lazy, so very large or endless sequences work.

## Cons

* For a simple collection it is extra classes with no gain.
* An iterator can be slower than a direct index loop, because of the extra calls and objects.
* An iterator knows the collection's internals, so the two must change together.
* Changes to the collection during iteration need care.

## In .NET

* **`IEnumerable<T>` and `IEnumerator<T>`** are this pattern. `IEnumerable<T>.GetEnumerator()` is `CreateIterator`, and `MoveNext` and `Current` are the same as here. `IEnumerator<T>` also has `Reset` (rarely used) and is `IDisposable`.
* **`foreach`** calls `GetEnumerator`, `MoveNext`, `Current`, and `Dispose` for you. It also works on any type with a `GetEnumerator` method (duck typing), without the interface.
* **`yield return`** lets the compiler write the iterator class. `BookTree`'s in-order walk can be a recursive method with `yield return`, and the stack goes away.
* **LINQ** is a chain of lazy iterators (`Where`, `Select`, `Take`). Nothing runs until the result is walked.
* **`IAsyncEnumerable<T>` and `await foreach`** are the async version, for data that arrives over time (pages, streams).
* **`List<T>` checks a version number** and throws `InvalidOperationException` if it changes during `foreach`, like `Shelf` does.
* **`Span<T>` and `ref struct` enumerators** avoid allocations for hot paths.
* In real code, implement `IEnumerable<T>` and use `yield return`. The hand-written classes in this example are for learning the pattern.

## Compared with other patterns

* **Composite**: often walked with an iterator, such as a depth-first walk through a tree, which hides the recursion.
* **Visitor**: also goes through a structure, but it adds an operation for each element type. An iterator only gives access to items, and a visitor is often used on what the iterator returns.
* **Memento**: an iterator can save its position as a memento to go back to it.
* **Factory Method**: `CreateIterator` is a factory method, so each collection decides which iterator it returns.
* **Strategy**: a collection can offer different iterators, which is like choosing a walking strategy.
* **Observer**: tells about changes. An iterator pulls items, while an observer is pushed events. `IObservable<T>` is the push twin of `IEnumerable<T>`.

## JavaScript

* The pattern is built into the language. An object with a `[Symbol.iterator]()` method is iterable, and it returns an object with `next()` that gives `{ value, done }`. `for...of`, spread, destructuring, `Array.from`, and `Map` and `Set` all use it.
* Generator functions (`function*` and `yield`) are the short way to write an iterator, like `yield return` in C#. They are lazy and can be endless.
* Async iterators (`Symbol.asyncIterator`, `async function*`, `for await...of`) are used for streams and paged APIs.
* `Array.prototype.entries`, `keys`, and `values` return iterators. Newer engines add iterator helpers (`map`, `filter`, `take` on iterators), which work like LINQ.
* A plain object is not iterable. Use `Object.entries(obj)` to walk it.
* An iterator object from `map.values()` is used up after one pass. Walking it again gives nothing.

## TypeScript

* The built-in types `Iterable<T>`, `Iterator<T>`, `IterableIterator<T>`, `AsyncIterable<T>`, and `Generator<T>` describe the pattern, so a function can take `Iterable<Book>` and accept arrays, sets, maps, and your own classes.
* Write `*[Symbol.iterator](): Iterator<T>` in a class to make it iterable, and the type checker checks the result.
* `target` and `downlevelIteration` in `tsconfig.json` affect how `for...of` and spread work for iterables other than arrays in old targets.
* A generator's type is `Generator<Yielded, Returned, Received>`. Most code only needs the first.
