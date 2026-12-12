namespace Iterator;

///<summary>
///  A collection that can create an iterator over itself.
///</summary>
internal interface IIterable<out T>
{
    IIterator<T> CreateIterator();
}
