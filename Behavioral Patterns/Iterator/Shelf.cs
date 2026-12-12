namespace Iterator;

///<summary>
///  A collection backed by a list. It offers two ways to walk it: front to back and back to front.
///</summary>
internal sealed class Shelf : IIterable<Book>
{
    private readonly List<Book> _books = [];
    private int _version;

    public void Add(Book book)
    {
        _books.Add(book);
        _version++;
    }

    public IIterator<Book> CreateIterator() => new ShelfIterator(this, reverse: false);

    public IIterator<Book> CreateReverseIterator() => new ShelfIterator(this, reverse: true);

    // Nested, so it can read the list without the shelf exposing it.
    private sealed class ShelfIterator(Shelf shelf, bool reverse) : IIterator<Book>
    {
        private readonly int _step = reverse ? -1 : 1;
        private readonly int _version = shelf._version;
        private int _index = reverse ? shelf._books.Count : -1;

        public Book Current => _index >= 0 && _index < shelf._books.Count
            ? shelf._books[_index]
            : throw new InvalidOperationException("There is no current item.");

        public bool MoveNext()
        {
            // Same rule as List<T>: changing the collection during iteration is an error.
            if (_version != shelf._version)
                throw new InvalidOperationException("The shelf was changed during iteration.");

            _index += _step;
            return _index >= 0 && _index < shelf._books.Count;
        }
    }
}
