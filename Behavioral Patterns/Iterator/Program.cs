using Iterator;

var books = new[]
{
    new Book("Moby Dick", "Herman Melville"),
    new Book("1984", "George Orwell"),
    new Book("The Great Gatsby", "F. Scott Fitzgerald"),
    new Book("Dune", "Frank Herbert"),
};

var shelf = new Shelf();
var tree = new BookTree();
foreach (var book in books)
{
    shelf.Add(book);
    tree.Add(book);
}

// 1. One collection, two ways to walk it.
Print("Shelf, front to back", shelf.CreateIterator());
Print("Shelf, back to front", shelf.CreateReverseIterator());

// 2. A different structure, the same client code. The tree gives alphabetical order.
Print("Tree, alphabetical", tree.CreateIterator());

// 3. Each iterator keeps its own position.
var first = shelf.CreateIterator();
var second = shelf.CreateIterator();
first.MoveNext();
first.MoveNext();
second.MoveNext();
Console.WriteLine($"\nTwo iterators on one shelf: first is at '{first.Current.Title}', second is at '{second.Current.Title}'");

// 4. Errors.
Console.WriteLine();
try
{
    _ = shelf.CreateIterator().Current;
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"Current before MoveNext -> {e.Message}");
}

var running = shelf.CreateIterator();
running.MoveNext();
shelf.Add(new Book("Emma", "Jane Austen"));
try
{
    running.MoveNext();
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"Add during iteration    -> {e.Message}");
}

// The client knows only IIterator<Book>, not the collection behind it.
static void Print(string label, IIterator<Book> iterator)
{
    Console.WriteLine($"\n{label}:");
    while (iterator.MoveNext())
        Console.WriteLine($"  {iterator.Current.Title} by {iterator.Current.Author}");
}
