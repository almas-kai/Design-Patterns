# Observer Pattern

Also known as: Publish-Subscribe (in the narrow sense, see the comparison below), Listener, Dependents, Event Subscriber.

Observer lets an object (the subject) keep a list of other objects (the observers) and tell them when something happens. The subject doesn't know what the observers do. It only knows that they implement one interface. Observers can join and leave at run time.

Example: an `Airline` is the subject, and `Passenger` objects are the observers. A passenger calls `airline.Subscribe(...)`. When `airline.DelayFlight(...)` runs, the airline calls `OnFlightDelayed` on every subscriber. `Program.cs` subscribes Alex and Jacob, delays a flight, unsubscribes Jacob, and delays it again. Only Alex gets the second message.

## The problem it solves

One object changes, and others must react. The easy ways are bad. The changing object can call the others directly, but then it depends on all of them, and each new reaction means a change in it. Or the others can poll it ("did it change yet?"), which wastes time and reacts late. With the pattern, the subject only holds a list of the interface type. A new reaction is a new observer, and the subject stays the same.

## When to use it

Use it when you notice one of these signs:

* **A change in one object must update other objects,** and you don't know in advance how many, or which ones.
* **The set of listeners changes at run time.** Objects must be able to start and stop listening.
* **The subject should not depend on its listeners.** A UI, a logger, a cache and a mailer can all react to the same change, and the subject knows none of them.
* **You are about to write polling code** that asks "has it changed?" in a loop.

Skip it when:

* There is one fixed receiver. A direct call (or a callback parameter) is simpler.
* The reactions must run in a strict order, or one must complete before the next starts. Observers should not rely on the order.
* The senders and receivers must not know each other at all, or live in different processes. Use a broker or a message queue (see Event Broker).

## Roles

* **Subject / Publisher** (`Airline`): holds the list of observers, has `Subscribe` and `Unsubscribe`, and notifies them.
* **Observer interface** (`IFlightObserver`): the one method the subject calls.
* **Concrete observer / Subscriber** (`Passenger`): reacts to the notification.
* **Client** (`Program.cs`): creates the subject and the observers, and connects them.

## Implementation steps

1. Split the code into the part that changes (the subject) and the parts that react (the observers).
2. Declare the observer interface. Decide what it passes: the new data itself (push), or only a reference to the subject so the observer can read what it needs (pull). Here the data is passed, and the subject goes along as context.
3. Give the subject a list of observers, and `Subscribe` and `Unsubscribe` methods.
4. In the subject, write the notify code: loop over the observers and call the interface method. Do it where the event happens (`DelayFlight`).
5. Loop over a copy of the list, so an observer can unsubscribe while it is being notified.
6. Write the concrete observers, and let the client subscribe them.

## Pitfalls

* **Lost observers and memory leaks** (the "lapsed listener" problem). The subject holds a reference to every observer. An observer that forgets to unsubscribe can't be garbage collected as long as the subject lives, and it keeps getting notifications. This is the most common bug with .NET events.
  * **When it happens:** the subject lives longer than the observers. Typical cases are a static event, a singleton service, an app-wide event bus, or a long-lived model with short-lived windows, pages or view models subscribed to it. The reverse is safe: if the observer lives longer, the subject is collected when nothing else uses it.
  * **Hidden cases:** a lambda or anonymous method handler keeps its captured `this` alive, and it is easy to get wrong when you try to remove it with `-=`, unless you stored the delegate in a variable. A "dead" observer also still runs its handler, which can cause wrong behaviour as well as wasted memory.
  * **How to spot it:** memory grows while a screen is opened and closed repeatedly, or a closed screen still reacts to events. Take two memory snapshots (Visual Studio Diagnostic Tools, dotMemory) and look for instances that should be gone, then follow their reference path back to the subject.
  * **How to avoid it:**
    * Unsubscribe when the observer is done with the subject: `-=` or `Unsubscribe` in `Dispose` or in a window's `Closed` handler.
    * Return an `IDisposable` from `Subscribe`, so the observer unsubscribes by disposing it (the `IObservable<T>` way). It can also be tied to a `CancellationToken` with `token.Register`, so unsubscribing happens in one place.
    * Use weak references. Either the subject keeps a list of `WeakReference<T>` (and must skip and remove dead entries), or in WPF the observer subscribes through `WeakEventManager`, which does that work for you. A handler can still run until the garbage collector collects the observer.
    * Give the subject and its observers the same lifetime (for example, create both per screen), so nothing long-lived holds them.
* **Changing the list during the loop.** If an observer unsubscribes (or subscribes someone) while the subject loops, a `List<T>` throws `InvalidOperationException`. Loop over a copy, as here.
* **One failing observer.** If one observer throws, the loop stops, and the observers after it are not notified. Decide whether the subject catches the exceptions or lets them out.
* **Order.** The order of notifications is only an implementation detail. Don't write code that depends on it.
* **Cascades and cycles.** An observer that changes the subject (or another subject) can trigger more notifications. Two objects observing each other can loop forever.
* **Slow observers.** The notify loop is synchronous here, so a slow observer blocks the subject and all the others. Send the work to a queue or `Task` if needed.
* **Threads.** The list is not thread-safe. If subscribing and notifying happen on different threads, lock, or use an immutable copy.
* **Hard to follow.** The call goes through an interface to unknown code, so it is hard to see who reacts to what from the subject's code alone.
* **Unwanted notifications.** If the subject notifies on every small change, the observers may do too much work. Notify once for a group of changes.

## Pros

* The subject depends only on an interface, not on the concrete observers (loose coupling).
* It follows the Open/Closed principle: you add new observers without changing the subject.
* Observers can be added and removed at run time.
* It replaces polling with notification.
* One subject can serve any number of observers.

## Cons

* Observers are notified in an unspecified order.
* Memory leaks when observers don't unsubscribe.
* Cascades of updates are hard to debug, and the flow of control is less visible.
* An exception or a slow observer can affect the subject and the other observers.
* More types and wiring than a direct call.

## In .NET

* **Events and delegates** are the built-in Observer. `event EventHandler<T>` is the subject's list, `+=` is subscribe, and `-=` is unsubscribe. In real C# code, an event is nearly always better than a hand-made interface and list. The classic form here is useful to learn how it works, or when the observer has several related methods.
* **`IObservable<T>` and `IObserver<T>`** (namespace `System`) are the framework's interfaces for push-based notification. `Subscribe` returns an `IDisposable`, and disposing it unsubscribes. An observer has `OnNext`, `OnError` and `OnCompleted`. Reactive Extensions (the `System.Reactive` package) builds queries over them.
* **`INotifyPropertyChanged` and `INotifyCollectionChanged`** (`ObservableCollection<T>`) are used by WPF, WinUI and MAUI bindings. The UI observes the view model.
* **`BindingList<T>`** (namespace `System.ComponentModel`) is the older list for Windows Forms data binding. It raises a `ListChanged` event when items are added, removed or replaced, or when the list is cleared. If the items implement `INotifyPropertyChanged`, it also raises `ListChanged` when a property of an item changes. `ObservableCollection<T>` only reports changes to the list itself, not to the items inside.
* **Weak events:** WPF has `WeakEventManager` so a long-lived subject doesn't keep short-lived observers in memory.
* **`CancellationToken.Register`** adds a callback that runs when the token is cancelled. `FileSystemWatcher`, `Console.CancelKeyPress` and `AppDomain.ProcessExit` are other events in the same style.
* **Note:** a multicast delegate runs its handlers one after another, and an exception in one handler stops the rest, as in the loop here.

## Compared with other patterns

* **Mediator**: a mediator is a central object that routes the communication between many objects. Observer is a direct one-to-many link from one subject to its observers. Mediator is often built on Observer: the colleagues notify the mediator, and it reacts.
* **Event Broker / Publish-Subscribe**: a broker sits between publishers and subscribers, and they don't know each other. In Observer the observers subscribe to the subject itself, and the two know each other, at least through an interface. Many people use "Publish-Subscribe" for both.
* **Chain of Responsibility**: the request goes along a chain until one handler takes it. In Observer, every observer gets the notification.
* **Command**: a notification can carry a command, and observers can run it. Command is also how you add undo to the reactions.
* **State**: the context can notify observers when its state changes. They work well together.
* **Memento**: an observer can save the state from a notification, to rebuild it later.

## JavaScript

* Browsers have it built in: `element.addEventListener('click', handler)` and `removeEventListener` are Observer. `EventTarget` and `CustomEvent` let you do the same on your own objects.
* The same leak exists in JavaScript: a listener on a long-lived target (such as `window` or `document`) keeps its closure alive. Call `removeEventListener`, or pass `{ signal }` from an `AbortController` to `addEventListener` and call `abort()` to remove all of them at once.
* The `MutationObserver`, `IntersectionObserver`, `ResizeObserver` and `PerformanceObserver` APIs are observers of the DOM and the page.
* Node.js has `EventEmitter` (`on`, `off`, `emit`). Unlike a C# event, an `EventEmitter` prints a warning when you add more than 10 listeners for one event, as a hint of a leak.
* A function is enough as an observer, so no interface is needed: a subject can hold a `Set` of callbacks. `subscribe` can return the unsubscribe function.
* A `Proxy` can watch property changes on an object and notify subscribers. This is how many reactive frameworks work.
* RxJS (Observables) is the JavaScript version of Reactive Extensions.

## TypeScript

* Type the listener: `type Listener<T> = (value: T) => void;`. A generic class `Subject<T>` with `subscribe(listener: Listener<T>): () => void` is a few lines.
* A map of event names to payload types (`interface Events { delayed: { flight: string; at: Date } }`) makes `on` and `emit` type-safe. The compiler checks both the name and the payload.
* The built-in `EventTarget` and `addEventListener` have typed overloads for DOM events (`HTMLElementEventMap`), but custom events need your own typing.
