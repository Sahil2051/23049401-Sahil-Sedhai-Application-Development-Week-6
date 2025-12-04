using System;
using System.Collections.Generic;
using System.Linq;

public record Book(string Title, decimal Price);
public record Student(string Name, int Id);

public static class LinqTasks
{
    public static IEnumerable<int> GetSquaredNumbers()
    {
        var numbers = new[] { 1, 2, 3, 4, 5 };
        return numbers.Select(n => n * n);
    }

    public static IEnumerable<Book> GetPremiumBooks(IEnumerable<Book> books)
    {
        if (books is null) throw new ArgumentNullException(nameof(books));
        return books.Where(b => b.Price > 1000m);
    }

    public static IEnumerable<Student> GetTopStudentsAlphabetically(IEnumerable<Student> students, int take = 10)
    {
        if (students is null) throw new ArgumentNullException(nameof(students));
        return students.OrderBy(s => s.Name, StringComparer.OrdinalIgnoreCase).Take(take);
    }

    // Demo runner — call LinqTasks.RunDemo() from Program.Main()
    public static void RunDemo()
    {
        Console.WriteLine("Squared numbers:");
        foreach (var sq in GetSquaredNumbers())
            Console.WriteLine(sq);

        Console.WriteLine();

        var books = new List<Book>
        {
            new("C# in Depth", 1500m),
            new("Intro to LINQ", 950m),
            new("Advanced .NET", 2500m),
            new("Beginners Guide", 750m),
            new("Design Patterns", 1200m)
        };

        Console.WriteLine("Premium books (Price > Rs. 1000):");
        foreach (var b in GetPremiumBooks(books))
            Console.WriteLine($"{b.Title} - Rs. {b.Price}");

        Console.WriteLine();

        var students = new List<Student>
        {
            new("Zara", 1),
            new("Aman", 2),
            new("Lina", 3),
            new("Bimal", 4),
            new("Chris", 5),
            new("Dina", 6),
            new("Eshan", 7),
            new("Farah", 8),
            new("Gopal", 9),
            new("Hira", 10),
            new("Ishaan", 11),
            new("Jaya", 12)
        };

        Console.WriteLine("Top 10 students (alphabetically):");
        foreach (var s in GetTopStudentsAlphabetically(students))
            Console.WriteLine($"{s.Name} (Id: {s.Id})");
    }
}