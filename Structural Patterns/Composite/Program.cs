namespace Composite;

class Program
{
    static void Main()
    {
        Folder pets = new("My Pets");
        pets.Add(new FileNode("my_favourite_cat.jpg", 25));
        pets.Add(new FileNode("my_favourite_dog.jpg", 30));

        Folder vacations = new("Vacations");
        vacations.Add(new FileNode("beach.jpg", 40));
        Folder winter = new("Winter");
        winter.Add(new FileNode("snow.jpg", 35));
        vacations.Add(winter);

        Folder photos = new("Photos");
        photos.Add(pets);
        photos.Add(vacations);

        // The client calls the same methods on a whole tree, a subtree, or a single file.
        photos.Display();
        Console.WriteLine($"Total size of \"{photos.Name}\": {photos.Size}");

        IFileSystemItem item = winter;
        Console.WriteLine($"Size of \"{item.Name}\" alone: {item.Size}");

        Console.WriteLine();
        vacations.Delete();
        photos.Remove(vacations);
        photos.Display();
    }
}
