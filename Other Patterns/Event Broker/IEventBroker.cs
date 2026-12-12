namespace EventBroker;

///<summary>
///  The shared hub. Publishers send events to it and subscribers register handlers on it.
///  Neither side knows the other, they only know the broker and the event type.
///</summary>
public interface IEventBroker
{
    void Publish<TEvent>(TEvent @event);

    IDisposable Subscribe<TEvent>(Action<TEvent> handler);
}
