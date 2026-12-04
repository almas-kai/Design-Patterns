namespace Specification;

class Program
{
    static void Main()
    {
        List<Product> products =
        [
            new("Laptop", "Electronics", 1200m, 5),
            new("Headphones", "Electronics", 80m, 0),
            new("Mouse", "Electronics", 25m, 40),
            new("Novel", "Books", 15m, 12),
            new("Textbook", "Books", 90m, 3),
        ];

        // Small rules, defined once.
        Specification<Product> inStock = new InStockSpecification();
        Specification<Product> electronics = new InCategorySpecification("Electronics");
        Specification<Product> cheap = new PriceBelowSpecification(100m);

        // Selection: the same rules combined into a bigger one.
        Specification<Product> cheapAvailableElectronics = electronics.And(cheap).And(inStock);
        Print("Cheap electronics in stock", products.Where(cheapAvailableElectronics.IsSatisfiedBy));

        Specification<Product> notElectronics = electronics.Not();
        Print("Everything except electronics", products.Where(notElectronics.IsSatisfiedBy));

        Specification<Product> booksOrCheap = new InCategorySpecification("Books").Or(cheap);
        Print("Books or cheap", products.Where(booksOrCheap.IsSatisfiedBy));

        // Validation: the very same specification checks a single object.
        Product headphones = products[1];
        Console.WriteLine($"Can '{headphones.Name}' be ordered? {inStock.IsSatisfiedBy(headphones)}");
    }

    static void Print(string title, IEnumerable<Product> products)
    {
        Console.WriteLine($"{title}: {string.Join(", ", products.Select(p => p.Name))}");
    }
}
