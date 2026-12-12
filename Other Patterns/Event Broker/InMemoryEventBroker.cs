namespace EventBroker;

///<summary>
///  Keeps a list of handlers per event type and calls them in subscription order.
///  Not thread-safe, a real broker would need locking or a concurrent collection.
///</summary>
public sealed class InMemoryEventBroker : IEventBroker
{
    private readonly Dictionary<Type, List<Delegate>> _handlers = [];

    public void Publish<TEvent>(TEvent @event)
    {
        if (!_handlers.TryGetValue(typeof(TEvent), out List<Delegate>? handlers))
        {
            return;
        }

        // Iterate over a copy, so a handler can unsubscribe while the event is being delivered.
        foreach (Action<TEvent> handler in handlers.ToArray())
        {
            handler(@event);
        }
    }

    public IDisposable Subscribe<TEvent>(Action<TEvent> handler)
    {
        if (!_handlers.TryGetValue(typeof(TEvent), out List<Delegate>? handlers))
        {
            handlers = [];
            _handlers[typeof(TEvent)] = handlers;
        }

        handlers.Add(handler);
        return new Subscription(() => handlers.Remove(handler));
    }

    private sealed class Subscription(Action unsubscribe) : IDisposable
    {
        public void Dispose() => unsubscribe();
    }
}
