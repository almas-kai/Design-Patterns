namespace Iterator;

///<summary>
///  Walks through a collection one item at a time. It keeps its own position,
///  so the same collection can have many iterators at once.
///</summary>
internal interface IIterator<out T>
{
    T Current { get; }

    bool MoveNext();
}
