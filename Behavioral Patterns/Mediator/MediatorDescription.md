# Mediator

Also known as: Intermediary, Controller.

Mediator puts the communication between a group of objects into one object, the mediator. The objects (components) don't know each other and don't call each other. A component tells the mediator that something happened to it, and the mediator decides what the other components must do.

Think of planes near an airport. They don't talk to each other, each plane talks to the dispatcher, and the dispatcher keeps them from crashing into each other.

Example: a sign-up dialog (`SignUpDialog`) with a `CheckBox` (Subscribe), a `TextBox` (Email), and a `Button` (Submit). The rules are: the email box works only when the checkbox is checked, and Submit works only when the checkbox is unchecked or an email is typed. The components know only `IMediator` and call `Notify(this)` after a change. All the rules are in `SignUpDialog.ApplyRules`. `Program.cs` walks through four steps and prints each change of state.

## The problem it solves

When many objects must react to each other, they start to reference each other directly. The checkbox needs the text box and the button, the text box needs the button, and so on. Every new component adds links to all the others, the classes can't be reused alone, and the rules are spread over all of them. With the pattern, each component has one link (to the mediator), and the rules live in one place.

## When to use it

Use it when you notice one of these signs:

* **Components are tightly connected,** and changing one forces changes in many others.
* **A component can't be reused** in another place, because it drags its neighbours along.
* **The rules of interaction change often,** or differ between screens, and subclassing the components for each case is too much.
* **The rules are the interesting part** (what enables what), and you want to read and test them in one file.

Skip it when:

* Only two objects talk to each other. A direct reference is simpler.
* One object only announces events and doesn't care who listens. That is Observer.
* The mediator would just forward calls without any rules. It is then an extra layer.

## Roles

* **Mediator** (`IMediator`): the interface the components use. It declares `Notify`.
* **Concrete mediator** (`SignUpDialog`): knows all the components and holds the rules. It often creates them.
* **Components** (`Component`, `CheckBox`, `TextBox`, `Button`): have their own work, and know only the mediator.
* **Client** (`Program.cs`): uses the components, or the dialog that contains them.

## Implementation steps

1. Find the group of classes that are tangled together, and the rules between them.
2. Declare the mediator interface with one method for components to report events (here `Notify(Component sender)`).
3. Give the components a reference to the mediator. A common base class (`Component`) keeps it in one place.
4. Replace the direct calls between components with a call to the mediator.
5. Write the concrete mediator. Move the rules into it.
6. Decide how the mediator and the components meet. Here the mediator creates the components and passes `this`. The other way is `Register(component)`.

## Pitfalls

* **God object.** All the rules sit in one class, and it grows without limit. Split it by area (one mediator per dialog), or move some rules into small helper classes.
* **Too little information in the call.** `Notify(sender)` forces the mediator to check who called, with `if` chains. For many events, use an event type or a separate method for each event (`CheckBoxChanged`, `TextChanged`).
* **Mediator knows the concrete components.** It can read `Subscribe.Checked` only because it holds the concrete types. That is fine for one dialog, but it makes the mediator hard to reuse.
* **Rules that fight each other.** Two rules can change the same component in different ways. Put all the rules in one method (`ApplyRules`) that sets every dependent state from the current state, so the order doesn't matter.
* **Loops.** A component that changes another component in `Notify` can trigger `Notify` again. `Component.Enabled` ignores a change to the same value, and that stops the loop here.
* **Hidden flow.** A reader of `CheckBox` can't see what happens after `Toggle`. The logic is in the mediator, so say it in a comment or a name.
* **Circular creation.** The mediator needs the components, and the components need the mediator. Create the mediator first and let it create the components (as here), or register them after construction.
* **Leaks in event-based versions.** If the components subscribe to the mediator's events, unsubscribe when they go away.

## Pros

* The components are decoupled, so each can be reused and tested alone.
* The interaction rules are in one place and easy to read (SRP).
* New mediators for new cases are added without changing the components (OCP).
* A many-to-many mesh becomes a one-to-many star, which is easier to understand.

## Cons

* The mediator can become a huge class that knows everything.
* The complexity is moved, not removed. It is now in the mediator.
* The mediator is a single point of change, and a bug in it affects every component.
* For simple cases it adds indirection with no gain.

## In .NET

* **Windows Forms and WPF** use a form or a view model as the mediator. Controls raise events, and the form code (or the view model with data binding) changes the other controls.
* **MediatR** is a popular library, and it is a **dispatcher** rather than the GoF mediator. `Send` hands a request to one handler, `Publish` hands a notification to many. The sender doesn't know the handlers, which is the main idea of the pattern, but there are no component rules in one place.
* **Event aggregators** (Prism's `IEventAggregator`, messengers in MVVM toolkits) are a mediator for events: publishers and subscribers know only the aggregator.
* **Message brokers and buses** (MassTransit, Azure Service Bus, RabbitMQ) are the same idea between processes.
* **`System.Threading.Channels`** is a small in-process way to connect producers and consumers without them knowing each other.
* **ASP.NET Core controllers and minimal API handlers** coordinate services, so they work like mediators between the request and the domain.

## Compared with other patterns

* **Observer**: one subject tells many observers, and the subject doesn't know what they do. In Mediator the components send to one mediator, which knows them and holds the rules. A mediator is often built with an Observer inside (the components raise events, the mediator listens). Observer spreads the logic over the observers, and Mediator gathers it.
* **Facade**: simplifies a subsystem with a one-way interface, and the subsystem doesn't know the facade. A mediator is two-way, and the components know it.
* **Command**: MediatR-style requests are commands sent through a mediator. Command packs a request into an object, Mediator routes it.
* **Chain of Responsibility**: passes a request along a line of handlers. A mediator can pick the receiver itself.
* **Singleton**: a mediator is often a single object per screen or app, but it doesn't have to be, and a global one makes testing harder.

## JavaScript

* An event bus is the usual mediator. Node's `EventEmitter` and the browser's `EventTarget` and `CustomEvent` let modules talk through one object without importing each other.
* Redux and similar stores are a mediator: components dispatch actions to the store and never talk to each other.
* In React and Vue, the parent that holds the state and passes props and callbacks to the children acts as the mediator ("lifting state up").
* The DOM event system helps too: a parent element can catch events from its children (event delegation) and decide what to do.
* A mediator can be a plain object with functions. Classes and interfaces are not needed.

## TypeScript

* Type the events with a map, such as `interface Events { toggled: boolean; typed: string }`, and make the bus generic (`Bus<Events>`), so `emit` and `on` check the payload for each event name.
* Use an `IMediator` interface (or a type with a `notify` method) so components depend on the contract, and tests can pass a fake mediator.
* A discriminated union of events (`{ type: "toggled"; value: boolean } | { type: "typed"; text: string }`) lets the mediator use an exhaustive `switch`, and the compiler warns about an unhandled event.
* `EventTarget` with typed `CustomEvent<T>` works, but its types need a small wrapper to be strict.
