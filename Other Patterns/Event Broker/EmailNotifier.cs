namespace EventBroker;

///<summary>
///  A subscriber that can stop listening. Disposing it cancels the subscription,
///  otherwise the broker would keep it alive and keep calling it.
///</summary>
public sealed class EmailNotifier : IDisposable
{
    private readonly IDisposable _subscription;

    public EmailNotifier(IEventBroker broker) => _subscription = broker.Subscribe<OrderPlaced>(OnOrderPlaced);

    public void Dispose() => _subscription.Dispose();

    private static void OnOrderPlaced(OrderPlaced order)
    {
        Console.WriteLine($"  Email: confirmation sent for {order.Quantity} x {order.Product}.");
    }
}
