# Event Broker

Also known as: Event Aggregator, Event Bus, Message Bus, Publish-Subscribe (in-process).

An Event Broker is a shared hub for events. Components **publish** events to it and **subscribe** to the event types they care about. Publishers don't know who listens, and subscribers don't know who published. They only know the broker and the event type.

Example: an order system. `OrderService` publishes an `OrderPlaced` event. `Warehouse` reserves stock and `EmailNotifier` sends a confirmation, and `OrderService` knows about neither of them. See `Program.cs`: it places an order, so both subscribers react. Then the notifier unsubscribes, and the next order reaches only the warehouse.

## The problem it solves

When something happens, several other parts may need to react: update stock, send an email, write an audit entry. If the code that handles the event calls each of them, it must know them all, and every new reaction means editing it. If each part subscribes to the source with an `event` or an Observer, the parts still need a reference to the source.

With a broker, the source just announces what happened. A new reaction is a new subscriber, and nothing existing changes. The sources and the reactions can live in different modules that don't reference each other.

## When to use it

* Many unrelated components need to react to the same happening, and the publisher shouldn't know them.
* Publishers and subscribers live in different modules or layers that you want to keep from referencing each other.
* Reactions should be addable and removable at run time, such as a plugin or a screen that opens and closes.
* The reactions are side effects of the event, not part of the publisher's own job.

Skip it when:

* There is one source and one or two listeners that already know each other. A plain `event` or a direct call is clearer.
* The caller needs a result back or needs to know the work happened. A broker is fire and forget, so use a direct call or a request-response mechanism.
* The order of the steps matters and must be easy to read. An event flow hides the order in the subscriptions.

## Roles

* **Event** (`OrderPlaced`): an immutable record that says what happened. It is named in the past tense and carries the data subscribers need.
* **Broker** (`IEventBroker`, `InMemoryEventBroker`): keeps the subscriptions and delivers each event to the handlers of its type.
* **Publisher** (`OrderService`): creates an event and passes it to the broker.
* **Subscriber** (`Warehouse`, `EmailNotifier`): registers a handler for an event type and reacts when it is delivered.
* **Subscription**: the `IDisposable` that `Subscribe` returns. Disposing it unsubscribes.

## Implementation steps

1. Define the events as small immutable records.
2. Define the broker interface with `Publish<TEvent>` and `Subscribe<TEvent>`. `Subscribe` returns an `IDisposable`.
3. Implement the broker: a dictionary from the event type to a list of handlers. `Publish` calls every handler of that type. `Subscribe` adds one and returns an object that removes it on `Dispose`.
4. Give the broker to publishers and subscribers through their constructors.
5. A subscriber subscribes (usually in its constructor) and keeps the subscription, so it can dispose it when it is done.
6. A publisher creates an event and calls `Publish`.

## Pitfalls

* **Forgotten subscriptions.** The broker holds a reference to every handler, so a subscriber that never unsubscribes is never collected and keeps reacting. Return a disposable, and dispose it. Some brokers keep weak references instead.
* **Hard to follow.** Nothing in the publisher shows who reacts. To see the flow, you have to search for subscribers of the event type.
* **Order and failures.** Don't rely on the order of handlers. One handler that throws can stop the others, so decide whether the broker catches exceptions.
* **Event chains and loops.** A handler that publishes another event can start a cascade, or a cycle that never ends.
* **Changing the list while delivering.** A handler may unsubscribe during `Publish`, so the broker iterates over a copy, as this one does.
* **Threads.** This broker is not thread-safe. A shared one needs locking or concurrent collections, and handlers then run on the publisher's thread.
* **Weak contracts.** Events named by strings (topics) lose compile-time checks. Typed events are safer.
* **Across processes.** A real message broker brings delivery guarantees (at most once, at least once), duplicates, and ordering, which this in-memory version avoids.

## Pros

* Publishers and subscribers are decoupled. They share only the event type.
* New reactions are added without touching the publisher.
* Subscribers can come and go at run time.
* One event can have any number of subscribers, or none.

## Cons

* The flow is implicit, so it is harder to read, debug, and trace.
* Fire and forget: the publisher gets no result, and errors in subscribers don't reach it.
* The broker is a shared global point. With too many unrelated events, it becomes a hidden dependency of everything.
* Subscriptions can leak and cause stale reactions.

## In .NET

* There is no built-in event broker. The `event` keyword and `EventHandler` cover one source with its listeners, and the broker is the shared version of that.
* **MediatR** notifications (`INotification`, `Publish`) are an in-process broker with handlers found through dependency injection. Check the license of the version you pick.
* **CommunityToolkit.Mvvm** has `IMessenger` (`WeakReferenceMessenger`) for UI code. It holds weak references, so subscribers don't leak. **Prism** has its own `IEventAggregator`.
* **Reactive Extensions** (`System.Reactive`): a `Subject<T>` is a broker for one event type, and `OfType<T>()` filters by type.
* **System.Threading.Channels** is a producer and consumer queue. It fits one stream with a few readers better than many topics.
* **Out of process**, brokers such as Azure Service Bus, RabbitMQ, Kafka, MassTransit, and Wolverine do the same job between services, with delivery guarantees.

## Compared with other patterns

* **Mediator**: a mediator knows its components and holds the rules about who reacts to what (see `Behavioral Patterns/Mediator`). A broker knows nothing about its participants and routes only by event type, so it has no rules of its own. It is the more decoupled and the more implicit of the two.
* **Observer**: the observers subscribe to one specific subject. With a broker, they subscribe to an event type on a shared hub, and the publisher is anonymous. A broker is an Observer with the subject moved into a shared hub.
* **Command**: a command asks for something and has one handler. An event reports something that happened and has any number of subscribers.
* **Chain of Responsibility**: a request goes along a chain until one handler takes it. Here every subscriber gets the event.
* **CQRS** (see `../CQRS`): events are the usual way to carry changes from the write side to the read side.
* **Singleton / Ambient Context**: a broker is often shared through one of these. Prefer passing it through constructors, as this example does, so the dependency is visible.

## JavaScript

* Browsers have it built in: `EventTarget` with `dispatchEvent` and `addEventListener`, and `CustomEvent` for data. Any `EventTarget` object can be a broker. `BroadcastChannel` does the same between tabs of one origin.
* In Node, `EventEmitter` (`on`, `emit`, `off`) is an event broker, with the event name as the topic.
* The event name is a string, so a typo is silently a different event. Constants or `Symbol`s help.
* Redux dispatches actions to reducers, and RxJS `Subject` is a broker you can filter and combine.
* There is no `IDisposable`. `subscribe` usually returns an unsubscribe function, and `addEventListener` also accepts an `AbortSignal` to remove listeners.

## TypeScript

* An event map makes the broker type-safe: `interface Events { orderPlaced: { product: string; quantity: number } }`. Then `publish<K extends keyof Events>(name: K, event: Events[K])` and `subscribe<K extends keyof Events>(name: K, handler: (event: Events[K]) => void)` check the payload for each name.
* Libraries such as `mitt` and `typed-emitter` provide this typing over a plain emitter.
* A discriminated union of events (`type AppEvent = { type: "orderPlaced", ... } | { type: "orderCancelled", ... }`) lets one handler `switch` over all of them with a checked exhaustive match.
* `EventEmitter` from Node accepts any arguments by default, so the typing has to come from your own wrapper or a typed library.
