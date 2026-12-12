namespace EventBroker;

///<summary>
///  An event: something that already happened. It is named in the past tense and carries the data subscribers need.
///</summary>
public sealed record OrderPlaced(string Product, int Quantity);
