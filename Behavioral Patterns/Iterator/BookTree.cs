namespace Iterator;

///<summary>
///  A binary search tree ordered by title. Its structure is not a list, but it gives
///  the same kind of iterator, so the client does not need to know the difference.
///</summary>
internal sealed class BookTree : IIterable<Book>
{
    private Node? _root;

    public void Add(Book book) => _root = Insert(_root, book);

    public IIterator<Book> CreateIterator() => new InOrderIterator(_root);

    private static Node Insert(Node? node, Book book)
    {
        if (node is null)
            return new Node(book);

        if (string.Compare(book.Title, node.Book.Title, StringComparison.OrdinalIgnoreCase) < 0)
            node.Left = Insert(node.Left, book);
        else
            node.Right = Insert(node.Right, book);

        return node;
    }

    private sealed class Node(Book book)
    {
        public Book Book { get; } = book;
        public Node? Left { get; set; }
        public Node? Right { get; set; }
    }

    ///<summary>
    ///  Visits the titles in alphabetical order. The stack remembers the way back up the tree.
    ///</summary>
    private sealed class InOrderIterator : IIterator<Book>
    {
        private readonly Stack<Node> _pending = new();
        private Node? _current;

        public InOrderIterator(Node? root) => PushLeftEdge(root);

        public Book Current => _current?.Book
            ?? throw new InvalidOperationException("There is no current item.");

        public bool MoveNext()
        {
            if (!_pending.TryPop(out _current))
                return false;

            PushLeftEdge(_current.Right);
            return true;
        }

        private void PushLeftEdge(Node? node)
        {
            for (; node is not null; node = node.Left)
                _pending.Push(node);
        }
    }
}
