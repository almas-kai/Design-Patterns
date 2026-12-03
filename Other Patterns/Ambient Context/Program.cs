using AmbientContext;

Invoice invoice = new();
Console.WriteLine($"Real clock: created at {invoice.CreatedAt}, overdue: {invoice.IsOverdue(30)}");

// Swap the ambient clock for a limited scope, e.g. in a test, to travel in time.
using (ClockContext.Use(new FixedClock(DateTime.Now.AddDays(31))))
{
    Console.WriteLine($"Fixed clock (+31 days): overdue: {invoice.IsOverdue(30)}");
}

Console.WriteLine($"Restored: overdue: {invoice.IsOverdue(30)}");
