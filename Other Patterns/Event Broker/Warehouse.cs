namespace EventBroker;

///<summary>
///  A subscriber. It reserves stock for every placed order.
///</summary>
public sealed class Warehouse
{
    private int _stock = 10;

    public Warehouse(IEventBroker broker) => broker.Subscribe<OrderPlaced>(OnOrderPlaced);

    private void OnOrderPlaced(OrderPlaced order)
    {
        _stock -= order.Quantity;
        Console.WriteLine($"  Warehouse: reserved {order.Quantity} x {order.Product}, {_stock} left.");
    }
}
