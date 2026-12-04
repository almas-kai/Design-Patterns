namespace AmbientContext;

///<summary>
///  Notice that Invoice doesn't receive a clock through its constructor, it just reads the ambient one.
///</summary>
public class Invoice
{
    public DateTime CreatedAt { get; } = ClockContext.Current.Now;

    public bool IsOverdue(int paymentDays) => ClockContext.Current.Now > CreatedAt.AddDays(paymentDays);
}
