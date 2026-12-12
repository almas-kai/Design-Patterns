namespace EventBroker;

///<summary>
///  A publisher. It announces that an order was placed and doesn't know who, if anyone, reacts.
///</summary>
public sealed class OrderService(IEventBroker broker)
{
    public void Place(string product, int quantity)
    {
        Console.WriteLine($"Order placed: {quantity} x {product}.");
        broker.Publish(new OrderPlaced(product, quantity));
    }
}
