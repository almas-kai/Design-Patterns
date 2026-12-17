namespace NullObject;

///<summary>
///  The client. It calls the logger without any null check, because it always gets a logger.
///</summary>
internal sealed class OrderService(ILogger logger)
{
    private int _lastId;

    public int Place(string product, int quantity)
    {
        logger.Log($"Placing an order: {quantity} x {product}");

        int id = ++_lastId;

        logger.Log($"Order {id} placed");
        return id;
    }
}
